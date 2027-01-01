(() => {
  const el = document.querySelector('[data-route-editor]');

  if (!el || typeof L === 'undefined') {
    return;
  }

  const field = document.getElementById('RouteJson');
  const lengthInput = document.getElementById('LengthKm');
  const snapBox = document.querySelector('[data-route-snap]');
  const info = document.querySelector('[data-route-info]');
  const status = document.querySelector('[data-route-status]');
  const button = name => document.querySelector(`[data-route-${name}]`);

  const routeMap = window.RouteMap(el, { hint: 'Klikaj na mapie kolejne punkty trasy' });
  const map = routeMap.map;
  const layer = L.layerGroup().addTo(map);

  let segments = [];
  let busy = false;

  const points = () => segments.flat();
  const round = n => Math.round(n * 1e5) / 1e5;
  const formatKm = n => n.toFixed(2).replace('.', ',');

  function lengthKm(pts) {
    let meters = 0;

    for (let i = 1; i < pts.length; i++) {
      meters += map.distance(pts[i - 1], pts[i]);
    }

    return meters / 1000;
  }

  function addDot(point, isStart) {
    L.circleMarker(point, {
      radius: isStart ? 8 : 5,
      color: '#0a0b0c',
      weight: 2,
      fillColor: isStart ? '#c8f031' : '#f1f2ec',
      fillOpacity: 1,
      interactive: false
    }).addTo(layer);
  }

  function describe(pts) {
    if (pts.length === 0) {
      return 'Kliknij na mapie, gdzie jest start.';
    }

    if (pts.length === 1) {
      return 'Start ustawiony. Klikaj kolejne punkty trasy.';
    }

    const km = lengthKm(pts);
    let text = `Długość trasy: <b>${formatKm(km)} km</b>`;

    const target = parseFloat((lengthInput?.value || '').replace(',', '.'));

    if (target > 0) {
      const diff = km - target;

      if (Math.abs(diff) < 0.05) {
        text += ' · zgadza się z dystansem';
      } else if (diff > 0) {
        text += ` · o ${formatKm(diff)} km za długa`;
      } else {
        text += ` · brakuje ${formatKm(-diff)} km`;
      }
    }

    return text;
  }

  function render() {
    layer.clearLayers();
    const pts = points();

    if (pts.length > 1) {
      L.polyline(pts, { color: '#0a0b0c', weight: 10, opacity: .85, lineJoin: 'round' }).addTo(layer);
      L.polyline(pts, { color: '#c8f031', weight: 5, lineJoin: 'round', lineCap: 'round' }).addTo(layer);
    }

    segments.slice(1).forEach(segment => addDot(segment[segment.length - 1], false));

    if (pts.length) {
      addDot(pts[0], true);
    }

    field.value = pts.length > 1
      ? JSON.stringify(pts.map(p => [round(p[0]), round(p[1])]))
      : '';

    info.innerHTML = describe(pts);

    button('undo').disabled = segments.length === 0;
    button('clear').disabled = segments.length === 0;
    button('loop').disabled = pts.length < 3;
  }

  async function streetPath(a, b) {
    const url = `https://routing.openstreetmap.de/routed-foot/route/v1/driving/${a[1]},${a[0]};${b[1]},${b[0]}?overview=full&geometries=geojson`;
    const response = await fetch(url);

    if (!response.ok) {
      throw new Error(response.status);
    }

    const json = await response.json();

    return json.routes[0].geometry.coordinates.map(c => [c[1], c[0]]);
  }

  async function addPoint(point) {
    if (busy) {
      return;
    }

    const pts = points();

    if (pts.length === 0) {
      segments.push([point]);
      render();
      return;
    }

    let segment = [point];
    status.textContent = '';

    if (snapBox.checked) {
      busy = true;
      el.classList.add('is-busy');

      try {
        const path = await streetPath(pts[pts.length - 1], point);

        if (path.length > 1) {
          segment = path.slice(1);
        }
      } catch {
        status.textContent = 'Nie udało się dopasować odcinka do ulic, dodano prostą linię.';
      } finally {
        busy = false;
        el.classList.remove('is-busy');
      }
    }

    segments.push(segment);
    render();
  }

  function load() {
    try {
      const pts = JSON.parse(field.value);

      if (Array.isArray(pts) && pts.length > 1) {
        segments = [[pts[0]], pts.slice(1)];
        map.fitBounds(L.latLngBounds(pts), { padding: [36, 36], animate: false });
        return true;
      }
    } catch {
    }

    return false;
  }

  function centerOnPlace() {
    map.setView([52.1, 19.4], 6);

    const query = el.dataset.place;

    if (!query) {
      return;
    }

    fetch(`https://nominatim.openstreetmap.org/search?format=json&limit=1&q=${encodeURIComponent(query)}`)
      .then(response => response.json())
      .then(results => {
        if (results[0] && segments.length === 0) {
          map.setView([+results[0].lat, +results[0].lon], 14);
        }
      })
      .catch(() => { });
  }

  map.on('click', e => addPoint([e.latlng.lat, e.latlng.lng]));

  button('undo').addEventListener('click', () => {
    segments.pop();
    render();
  });

  button('clear').addEventListener('click', () => {
    if (confirm('Usunąć całą trasę?')) {
      segments = [];
      render();
    }
  });

  button('loop').addEventListener('click', () => addPoint(points()[0]));

  lengthInput?.addEventListener('input', render);

  if (!load()) {
    centerOnPlace();
  }

  render();
})();
