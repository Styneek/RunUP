window.RouteMap = (el, opts = {}) => {
  const map = L.map(el, {
    zoomControl: true,
    scrollWheelZoom: false,
    attributionControl: true
  });

  L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
    maxZoom: 19,
    className: 'map-tiles',
    attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
  }).addTo(map);

  const hint = document.createElement('p');
  hint.className = 'map__hint';
  hint.textContent = opts.hint || 'Kliknij mapę, aby przybliżać kółkiem';
  el.appendChild(hint);

  map.on('click focus', () => {
    map.scrollWheelZoom.enable();
    el.classList.add('is-active');
  });

  map.on('mouseout', () => {
    map.scrollWheelZoom.disable();
    el.classList.remove('is-active');
  });

  const layer = L.layerGroup().addTo(map);

  const distance = (a, b) => map.distance(a, b);

  function pointAt(pts, cumulative, fraction) {
    const target = cumulative[cumulative.length - 1] * fraction;
    const i = cumulative.findIndex(c => c >= target);

    if (i <= 0) {
      return pts[Math.max(0, i)];
    }

    const t = (target - cumulative[i - 1]) / (cumulative[i] - cumulative[i - 1] || 1);
    const [lat1, lng1] = pts[i - 1];
    const [lat2, lng2] = pts[i];

    return [lat1 + (lat2 - lat1) * t, lng1 + (lng2 - lng1) * t];
  }

  function addPin(point, cls, text) {
    L.marker(point, {
      keyboard: false,
      title: text,
      zIndexOffset: 1000,
      icon: L.divIcon({
        className: '',
        html: `<span class="end-pin end-pin--${cls}">${text}</span>`,
        iconSize: [0, 0]
      })
    }).addTo(layer);
  }

  function show(pts, km) {
    layer.clearLayers();

    L.polyline(pts, { color: '#0a0b0c', weight: 10, opacity: .85, lineJoin: 'round' }).addTo(layer);
    L.polyline(pts, { color: '#c8f031', weight: 5, lineJoin: 'round', lineCap: 'round' }).addTo(layer);

    const cumulative = [0];

    for (let i = 1; i < pts.length; i++) {
      cumulative.push(cumulative[i - 1] + distance(pts[i - 1], pts[i]));
    }

    const step = km > 22 ? 5 : km > 11 ? 2 : 1;

    for (let k = step; k < km - 0.4; k += step) {
      L.marker(pointAt(pts, cumulative, k / km), {
        interactive: false,
        keyboard: false,
        icon: L.divIcon({
          className: '',
          html: `<span class="km-pin">${k}</span>`,
          iconSize: [24, 24],
          iconAnchor: [12, 12]
        })
      }).addTo(layer);
    }

    const isLoop = distance(pts[0], pts[pts.length - 1]) < 150;

    if (isLoop) {
      addPin(pts[0], 'start', 'Start i meta');
    } else {
      addPin(pts[pts.length - 1], 'meta', 'Meta');
      addPin(pts[0], 'start', 'Start');
    }

    map.fitBounds(L.latLngBounds(pts), { padding: [36, 36], animate: false });

    return cumulative[cumulative.length - 1] / 1000;
  }

  return {
    map,
    show,
    resize: () => map.invalidateSize()
  };
};
