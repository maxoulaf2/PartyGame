#!/usr/bin/env bash
# Shows the TV screen of PartyGame full screen on the Pi's HDMI output: run by the partygame-kiosk service,
# installed by install.sh --kiosk. When Chromium exits or crashes, cage exits too and systemd starts this
# script again.
set -euo pipefail

port=${Network__Port:-5000}
url="http://localhost:$port"

# Until the server answers, the screen stays black rather than showing an error page of the browser.
until curl -fsS "$url/health" >/dev/null 2>&1; do
    sleep 1
done

# The sound goes out through the TV: the first HDMI card (vc4hdmi on a Pi 3, vc4hdmi0 on a Pi 4 or 5),
# unless partygame.env names another one.
if [[ -z ${ALSA_CARD:-} ]]; then
    ALSA_CARD=$(grep -o '\[vc4hdmi[0-9]*' /proc/asound/cards 2>/dev/null | head -n 1 | tr -d '[' || true)
fi
# Read by the default ALSA configuration, in case Chromium falls back to ALSA without PipeWire.
export ALSA_CARD

# The HDMI card takes a single stream at a time: without a mixer, Chromium opens one per audio format and
# every format but the first plays silent (a stereo MP3 after the mono sounds of the build). PipeWire
# mixes them, in the user session that pam_systemd starts for the kiosk; Chromium reaches it through
# its PulseAudio server. Without it, the kiosk still shows the screen.
if systemctl --user start pipewire.socket pipewire-pulse.socket wireplumber.service; then
    # WirePlumber finds the cards a moment after it starts: the sink of the card ALSA_CARD names
    # (/proc/asound/<id> links to card<index>), rather than the default one, maybe the headphone jack.
    card=$(readlink "/proc/asound/${ALSA_CARD:-}" 2>/dev/null || true)
    card=${card#card}
    for _ in {1..20}; do
        sink=$(pactl list sinks 2>/dev/null |
            awk -v card="\"$card\"" '$1 == "Name:" { name = $2 } $1 == "alsa.card" && $3 == card { print name; exit }' || true)
        [[ -n $sink ]] && break
        sleep 0.5
    done
    if [[ -n ${sink:-} ]]; then
        export PULSE_SINK=$sink
        # WirePlumber gives a new sink 40 % on its cubic scale, about -24 dB: the TV sets the volume.
        pactl set-sink-mute "$sink" 0 || true
        pactl set-sink-volume "$sink" 100% || true
    else
        printf 'No PipeWire sink for the sound card %s: Chromium plays on the default one\n' "${ALSA_CARD:-?}" >&2
    fi
else
    printf 'PipeWire did not start: Chromium plays straight on the sound card, one audio format at a time\n' >&2
fi

browser=$(command -v chromium-browser || command -v chromium)

# A fresh profile in memory at each start: no session restore bubble, and no writes to the SD card.
profile=${XDG_RUNTIME_DIR:-/tmp}/partygame-kiosk
rm -rf "$profile"

# cage draws its cursor in the middle of the screen until the mouse first moves over the page, which then
# hides it (?kiosk): its cursor theme is a single transparent pixel, in the Xcursor format.
themes=${XDG_RUNTIME_DIR:-/tmp}/partygame-cursors
cursors=$themes/default/cursors
mkdir -p "$cursors"
# Header and table of contents (one 24 px image at byte 28), then the image: 1 × 1, transparent.
printf 'Xcur\x10\0\0\0\0\0\1\0\1\0\0\0\2\0\xfd\xff\x18\0\0\0\x1c\0\0\0''$\0\0\0\2\0\xfd\xff\x18\0\0\0\1\0\0\0\1\0\0\0\1\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0\0' \
    >"$cursors/default"
cp "$cursors/default" "$cursors/left_ptr"
export XCURSOR_PATH=$themes XCURSOR_THEME=default

flags=(
    --kiosk
    --ozone-platform=wayland
    --user-data-dir="$profile"
    --disk-cache-size=16777216
    --autoplay-policy=no-user-gesture-required
    --noerrdialogs
    --disable-session-crashed-bubble
    --disable-infobars
    --no-first-run
    --no-default-browser-check
    --disable-pinch
    --overscroll-history-navigation=0
    # Nothing leaves the local network: no updates, sync, translation, suggestions or crash reports.
    --check-for-update-interval=31536000
    --disable-component-update
    --disable-background-networking
    --disable-sync
    --disable-default-apps
    --disable-extensions
    --disable-breakpad
    --metrics-recording-only
    --safebrowsing-disable-auto-update
    --password-store=basic
    "--disable-features=Translate,MediaRouter,OptimizationHints,AutofillServerCommunication"
    # The Chromium of Raspberry Pi OS still calls Google at startup despite the flags above (updates,
    # sign-in, push messages): only localhost resolves, and any other request goes to a closed port.
    "--host-resolver-rules=MAP * ~NOTFOUND, EXCLUDE localhost"
    --proxy-server=http://127.0.0.1:9
)
# Extra flags from partygame.env, for example --disable-gpu if the GPU draws artefacts.
read -ra extra <<<"${KIOSK_CHROMIUM_FLAGS:-}"

# The interface of Chromium in French: it never offers to translate the French pages.
export LANGUAGE=fr

# ?kiosk hides the mouse cursor on the TV screen.
exec cage -- "$browser" "${flags[@]}" "${extra[@]}" "$url/display/?kiosk"
