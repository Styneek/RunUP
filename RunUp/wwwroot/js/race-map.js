(() => {
  const el = document.querySelector('[data-race-map]');
  const data = document.getElementById('race-routes');
  if (!el || !data || typeof L === 'undefined') return;

  const routes = JSON.parse(data.textContent);
  const tabs = [...document.querySelectorAll('[data-route-tab]')];
  const facts = document.querySelector('[data-race-facts]');
  const rmap = window.RouteMap(el);

  function select(i) {
    const r = routes[i];
    rmap.show(r.points, r.km);
    tabs.forEach((t, j) => t.setAttribute('aria-selected', String(j === i)));
    const km = String(Math.round(r.km * 100) / 100).replace('.', ',');
    facts.innerHTML = `<span><b>${r.name}</b> · ${km} km</span><span>Numery na trasie to kolejne kilometry</span>`;
  }

  tabs.forEach((t, i) => t.addEventListener('click', () => select(i)));
  select(0);
})();
