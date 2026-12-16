mergeInto(LibraryManager.library, {
  CopyTextToClipboard: function (textPtr) {
    var text = UTF8ToString(textPtr);

    function fallback() {
      var previous = document.activeElement;
      var area = document.createElement("textarea");
      area.value = text;
      area.style.position = "fixed";
      area.style.opacity = "0";
      document.body.appendChild(area);
      area.select();
      if (!document.execCommand("copy"))
        console.warn("Kopírování do schránky selhalo.");
      document.body.removeChild(area);
      if (previous) previous.focus();
    }

    if (navigator.clipboard && window.isSecureContext)
      navigator.clipboard.writeText(text).catch(fallback);
    else
      fallback();
  }
});