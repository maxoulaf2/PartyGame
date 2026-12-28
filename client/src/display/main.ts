import { mount } from 'svelte';
import { startErrorReporting } from '../shared/errors/errorReporting';
import '../shared/theme.css';
import '../shared/gala.css';
import './display.css';
import App from './App.svelte';

// First of all, so that an error of the first rendering is reported too.
startErrorReporting('Display');

// The kiosk of the Pi opens this page with ?kiosk: it has no mouse, its cursor is hidden (display.css).
document.documentElement.classList.toggle(
    'kiosk',
    new URLSearchParams(location.search).has('kiosk'),
);

const target = document.getElementById('app');
if (!target) {
    throw new Error('Missing #app element');
}

export default mount(App, { target });
