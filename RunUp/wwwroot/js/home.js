(() => {
  const $ = (selector, root = document) => root.querySelector(selector);
  const $$ = (selector, root = document) => [...root.querySelectorAll(selector)];

  const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const gsapOk = typeof gsap !== 'undefined' && typeof ScrollTrigger !== 'undefined';
  const motion = gsapOk && !reduce;

  document.documentElement.classList.add(motion ? 'js' : 'still');

  if (gsapOk) {
    gsap.registerPlugin(ScrollTrigger);
  }

  const flip = $('[data-flip]');

  if (flip) {
    const when = new Date(flip.dataset.flip);
    const units = { d: 3, h: 2, m: 2, s: 2 };

    const cardHTML = v => `
      <span class="fc__half fc__top"><span>${v}</span></span>
      <span class="fc__half fc__bot"><span>${v}</span></span>
      <span class="fc__half fc__top fc__flap"><span>${v}</span></span>
      <span class="fc__half fc__bot fc__flap"><span>${v}</span></span>`;

    Object.entries(units).forEach(([unit, count]) => {
      const cards = Array.from({ length: count }, () => `<span class="fc" data-v="0">${cardHTML(0)}</span>`);
      $(`[data-unit="${unit}"] .flip__cards`, flip).innerHTML = cards.join('');
    });

    const setDigit = (el, v) => {
      const old = el.dataset.v;

      if (old === v) {
        return;
      }

      el.dataset.v = v;
      const [top, bot, flapTop, flapBot] = $$('.fc__half span', el);

      if (!motion) {
        top.textContent = v;
        bot.textContent = v;
        flapTop.textContent = v;
        flapBot.textContent = v;
        return;
      }

      top.textContent = v;
      flapTop.textContent = old;
      flapBot.textContent = v;
      bot.textContent = old;

      el.classList.remove('is-flip');
      void el.offsetWidth;
      el.classList.add('is-flip');

      clearTimeout(el._t);
      el._t = setTimeout(() => {
        bot.textContent = v;
        flapTop.textContent = v;
        el.classList.remove('is-flip');
      }, 640);
    };

    const tick = () => {
      const ms = Math.max(0, when - Date.now());

      const values = {
        d: Math.floor(ms / 864e5),
        h: Math.floor(ms % 864e5 / 36e5),
        m: Math.floor(ms % 36e5 / 6e4),
        s: Math.floor(ms % 6e4 / 1e3)
      };

      Object.entries(units).forEach(([unit, count]) => {
        const text = String(Math.min(values[unit], 10 ** count - 1)).padStart(count, '0');
        $$(`[data-unit="${unit}"] .fc`, flip).forEach((el, i) => setDigit(el, text[i]));
      });
    };

    tick();
    setInterval(tick, 1000);
  }

  const list = $('[data-route-list]');

  if (list) {
    const routeData = JSON.parse($('#routes-data').textContent);
    const routes = new Map(routeData.map(r => [String(r.id), r]));
    const facts = $('[data-route-facts]');
    const routeMap = typeof L !== 'undefined' ? window.RouteMap($('[data-map]')) : null;
    const buttons = $$('.rt', list);

    const pick = button => {
      buttons.forEach(b => b.setAttribute('aria-selected', String(b === button)));

      facts.innerHTML = JSON.parse(button.dataset.facts)
        .map(([label, value]) => `<div><dt>${label}</dt><dd>${value}</dd></div>`)
        .join('');

      const route = routes.get(button.dataset.id);

      if (routeMap && route) {
        routeMap.show(route.points, route.km);
      }
    };

    list.addEventListener('click', e => {
      const button = e.target.closest('.rt');

      if (button) {
        pick(button);
      }
    });

    list.addEventListener('keydown', e => {
      if (!['ArrowDown', 'ArrowUp', 'ArrowRight', 'ArrowLeft'].includes(e.key)) {
        return;
      }

      const i = buttons.indexOf(document.activeElement);

      if (i < 0) {
        return;
      }

      e.preventDefault();

      const step = e.key === 'ArrowDown' || e.key === 'ArrowRight' ? 1 : -1;
      const next = (i + step + buttons.length) % buttons.length;

      buttons[next].focus();
      pick(buttons[next]);
    });

    if (buttons.length) {
      pick(buttons[0]);
    }
  }

  if (!motion) {
    return;
  }

  gsap.from('[data-word-l]', { yPercent: 110, opacity: 0, duration: 1.2, ease: 'expo.out', delay: .1 });
  gsap.from('[data-word-r]', { yPercent: 110, opacity: 0, duration: 1.2, ease: 'expo.out', delay: .22 });
  gsap.from('[data-media]', { scale: .82, opacity: 0, duration: 1.3, ease: 'expo.out', delay: .35 });
  gsap.from('.xhero__eyebrow, [data-hint]', { opacity: 0, y: 12, duration: .8, delay: .8, stagger: .1 });

  const media = $('[data-media]');

  const heroTimeline = gsap.timeline({
    defaults: { ease: 'none' },
    scrollTrigger: {
      trigger: '[data-xhero]',
      start: 'top top',
      end: 'bottom bottom',
      scrub: .7,
      invalidateOnRefresh: true
    }
  });

  heroTimeline
    .to(media, {
      width: () => innerWidth,
      height: () => innerHeight,
      borderRadius: 0,
      ease: 'power2.inOut',
      duration: .6
    }, 0)
    .to('[data-media] img', { scale: 1, duration: .6 }, 0)
    .to('[data-word-l]', { x: () => -innerWidth * .6, duration: .55, ease: 'power2.in' }, 0)
    .to('[data-word-r]', { x: () => innerWidth * .6, duration: .55, ease: 'power2.in' }, 0)
    .to('.xhero__eyebrow, [data-hint]', { opacity: 0, duration: .15 }, 0)
    .to('[data-shade]', { opacity: 1, duration: .25 }, .45)
    .fromTo('[data-end]',
      { autoAlpha: 0, y: 40 },
      { autoAlpha: 1, y: 0, duration: .2, ease: 'power2.out' }, .68)
    .to({}, { duration: .12 });

  $$('.reveal').forEach(el => {
    gsap.to(el, {
      opacity: 1,
      y: 0,
      duration: 1,
      ease: 'expo.out',
      scrollTrigger: { trigger: el, start: 'top 85%', once: true }
    });
  });

  gsap.from('[data-cards] .card', {
    y: 60,
    opacity: 0,
    duration: 1,
    stagger: .1,
    ease: 'expo.out',
    scrollTrigger: { trigger: '[data-cards]', start: 'top 85%', once: true }
  });

  gsap.from('.fill__bar i', {
    scaleX: 0,
    transformOrigin: 'left',
    duration: 1.4,
    ease: 'expo.out',
    stagger: .08,
    scrollTrigger: { trigger: '.next', start: 'top 70%', once: true }
  });
})();
