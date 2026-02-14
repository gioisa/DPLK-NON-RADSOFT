(() => {
    const $ProgressPercent = document.getElementById('ProgressPercent');
    const $ProgressBar = document.getElementById('ProgressBar');
    const $AppLoaderInformation = document.getElementById('App-Loader-Information');
    
    let total = 0;
    let finish = 0;

    const SetProgressBar = progress => {
        const _progress = Math.max(0, Math.min(100, Math.round(progress)));

        if ($ProgressPercent)
            $ProgressPercent.textContent = `${_progress}% Complete`

        if ($ProgressBar)
            $ProgressBar.style.width = `${_progress}%`;
    };

    const SetInformation = information => {
        if ($AppLoaderInformation)
            $AppLoaderInformation.textContent = information;
    };

    const BootResource = (type, name, defaultUri, integrity) => {
        if (type === 'dotnetjs') {
            return null;
        }

        total++;

        return fetch(defaultUri, { integrity: integrity })
            .then(response =>{
                const _response = response.body && response.body.getReader ? response.body.getReader() : null;
                if (!_response) {
                    finish++;
                    SetProgressBar(finish / total * 100);
                    return response;
                }

                const stream = new ReadableStream({
                    start(controller) {
                        function Pump() {
                            _response.read().then(({ done, value }) =>
                            {
                                if (done) {
                                    finish++;
                                    SetProgressBar(finish / total * 100);
                                    controller.close();
                                    return;
                                }

                                controller.enqueue(value);
                                
                                Pump();
                            });
                        }

                        Pump();
                    }
                });

                return new Response(stream, {
                    headers: {
                        'Content-Type': response.headers.get('Content-Type') || 'application/octet-stream'
                    }
                })
            });
    };

    Blazor.start({
        webAssembly: {
            loadBootResource: BootResource
        }
    }).catch(err => {
        SetInformation(`Something went wrong :: ${err}`);
        console.error(err);
    });
})();
