window.sesSistemi = {
    dinle: function (dotnetHelper) {
        var rec = new (window.SpeechRecognition || window.webkitSpeechRecognition)();
        rec.lang = 'tr-TR';
        rec.onresult = (e) => dotnetHelper.invokeMethodAsync('MetniYakala', e.results[0][0].transcript);
        rec.onerror = (e) => dotnetHelper.invokeMethodAsync('MetniYakala', "HATA: " + e.error);
        rec.start();
    }
};