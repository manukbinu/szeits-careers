import { ChartOptions } from 'chart.js';

/** Palette sourced directly from src/styles/_tokens.scss (--accent/--accent-2/--gold) plus two
 * muted neutrals from the generated Material tonal palette — no new colors invented. */
export const CHART_COLORS = ['#0d9488', '#4d7c0f', '#65a30d', '#8bb3ac', '#a0d663'];

const DARK_CHART_COLORS = ['#2dd4bf', '#84cc16', '#a3e635', '#9db3ac', '#c3e88d'];

/** Chart.js renders to a <canvas>, so it can't read CSS custom properties at draw time — this
 * mirrors the light/dark hex pairs from _tokens.scss directly instead. */
export function chartPalette(isDark: boolean): string[] {
  return isDark ? DARK_CHART_COLORS : CHART_COLORS;
}

export function baseChartOptions(isDark: boolean): ChartOptions {
  const gridColor = isDark ? 'rgba(255, 255, 255, 0.09)' : 'rgba(16, 32, 28, 0.09)';
  const textColor = isDark ? '#9db3ac' : '#5c6f68';

  return {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { labels: { color: textColor } },
    },
    scales: {
      x: { grid: { color: gridColor }, ticks: { color: textColor } },
      y: { grid: { color: gridColor }, ticks: { color: textColor } },
    },
  };
}
