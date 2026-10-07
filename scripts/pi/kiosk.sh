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
# unless partygame.env names another one. ALSA_CARD is read by the default ALSA configuration.
if [[ -z ${ALSA_CARD:-} ]]; then
    ALSA_CARD=$(grep -o '\[vc4hdmi[0-9]*' /proc/asound/cards 2>/dev/null | head -n 1 | tr -d '[' || true)
fi
export ALSA_CARD

browser=$(command -v chromium-browser || command -v chromium)

# A fresh profile in memory at each start: no session restore bubble, and no writes to the SD card.
profile=${XDG_RUNTIME_DIR:-/tmp}/partygame-kiosk
rm -rf "$profile"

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
