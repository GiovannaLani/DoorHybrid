mergeInto(LibraryManager.library, {
    handleMessageFromUnity: function (textMessage) {
        console.log("Sending " + textMessage + " to parent window");
        if (typeof UnityLoader !== 'undefined' && typeof UnityLoader.external !== 'undefined') {
            UnityLoader.external.Call("handleMessageFromUnity", textMessage);
        }
    },
});