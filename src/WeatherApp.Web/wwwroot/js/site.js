(function ($) {
    'use strict';

    var $root    = null;
    var $loading = null;
    var $error   = null;
    var $content = null;

    function show($el)   { $el.show(); }
    function hide($el)   { $el.hide(); }

    function setState(state) {
        hide($loading); hide($error); hide($content);
        if (state === 'loading') show($loading);
        if (state === 'error')   show($error);
        if (state === 'content') show($content);
    }

    // ISO from API: "2026-04-12T11:00:00+03:00" — read hour at fixed offset
    // to show Moscow wall time regardless of the visitor's local timezone.
    function formatHour(iso) {
        return iso.substr(11, 2) + ':00';
    }

    function formatDate(iso) {
        var d = new Date(iso + 'T00:00:00');
        return d.toLocaleDateString('ru-RU', { weekday: 'short', day: 'numeric', month: 'short' });
    }

    function renderCurrent(c) {
        $content.find('.current-icon').attr('src', c.iconUrl).attr('alt', c.condition);
        $content.find('.current-temp').text(c.tempC);
        $content.find('.current-condition').text(c.condition);
        $content.find('.current-humidity').text(c.humidity);
        $content.find('.current-wind').text(c.windKph);
    }

    function renderHourly(hours) {
        var $list = $content.find('.hourly-list').empty();
        $.each(hours, function (_, h) {
            $list.append(
                $('<div class="hourly-item"></div>')
                    .append($('<div></div>').text(formatHour(h.time)))
                    .append($('<img/>').attr('src', h.iconUrl).attr('alt', h.condition))
                    .append($('<div></div>').text(h.tempC + '°'))
            );
        });
    }

    function renderDaily(days) {
        var $list = $content.find('.daily-list').empty();
        $.each(days, function (_, d) {
            $list.append(
                $('<div class="col-sm-4 daily-item"></div>')
                    .append($('<div></div>').text(formatDate(d.date)))
                    .append($('<img/>').attr('src', d.iconUrl).attr('alt', d.condition))
                    .append($('<div></div>').text(d.minC + '° … ' + d.maxC + '°'))
                    .append($('<div></div>').text(d.condition))
            );
        });
    }

    function loadWeather() {
        setState('loading');
        $.ajax({
            url: '/api/weather',
            method: 'GET',
            dataType: 'json'
        }).done(function (data) {
            renderCurrent(data.current);
            renderHourly(data.hourly);
            renderDaily(data.daily);
            setState('content');
        }).fail(function (xhr) {
            var message = 'Не удалось загрузить данные';
            if (xhr.responseJSON && xhr.responseJSON.message) {
                message = xhr.responseJSON.message;
            }
            $error.find('.weather-error-message').text(message);
            setState('error');
        });
    }

    $(function () {
        $root    = $('#weather-root');
        $loading = $root.find('.weather-loading');
        $error   = $root.find('.weather-error');
        $content = $root.find('.weather-content');

        $root.on('click', '#retry', loadWeather);
        loadWeather();
    });
})(jQuery);
