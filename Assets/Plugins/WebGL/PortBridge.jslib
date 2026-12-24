mergeInto(LibraryManager.library, {

  PortShowExitOverlay: function () {
    try {
      window.dispatchEvent(new CustomEvent('megabonk:port-exit'));
    } catch (e) {
      if (typeof console !== 'undefined') console.warn('[Port] exit overlay failed: ' + e);
    }
  }

});
