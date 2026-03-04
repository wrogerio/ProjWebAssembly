// Safe wrapper to ensure DOM is ready before app.js executes
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', loadAppScript);
} else {
    loadAppScript();
}

function loadAppScript() {
    // Verify critical elements exist before loading main script
    if (!document.querySelector('.navbar-menu')) {
        console.warn('navbar-menu not found, skipping app.js initialization');
        return;
    }
    
    // Load app.js only after DOM is ready and elements exist
    var script = document.createElement('script');
    script.src = '/assets/js/app.js';
    script.defer = true;
    document.body.appendChild(script);
}
