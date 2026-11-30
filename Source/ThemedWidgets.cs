using System;
using System.Collections.Generic;
using RimWorld;
using UIRethemed.Core;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ResearchRethemed
{
    // Stand-ins for the vanilla calls inside the research window: each draws the UI Rethemed look, or calls vanilla when the look is off.
    internal static class ThemedWidgets
    {
        private const int CardHoverSalt = 52947;
        private const float TabGap = 4f;
        private const float TabHeight = 28f;
        // Vanilla's overflow tab rows: 32px for one row, 31px a row for more.
        private const float TabRowStep = 31f;

        private static string? stopResearchLabel;

        public static void MenuSection(Rect rect)
        {
            if (!Look.On)
            {
                Widgets.DrawMenuSection(rect);
                return;
            }
            if (Event.current.type != EventType.Repaint) return;
            Failsafe.Watch();
            try
            {
                Rounded.BeginBatch();
                try
                {
                    Rounded.Fill(rect, Theme.BGDark);
                    Rounded.Border(rect, Theme.WindowOutline);
                }
                finally
                {
                    Rounded.EndBatch();
                }
            }
            catch (Exception ex)
            {
                Look.Caught(ex);
            }
            Failsafe.Unwatch(Look.Part);
        }

        public static TabRecord? TabsOverflow<T>(Rect baseRect, List<T> tabs, float minTabWidth, float maxTabWidth) where T : TabRecord
        {
            if (!Look.On) return TabDrawer.DrawTabsOverflow(baseRect, tabs, minTabWidth, maxTabWidth);
            TabRecord? picked = null;
            Failsafe.Watch();
            try
            {
                picked = DrawTabs(baseRect, tabs, minTabWidth, maxTabWidth);
            }
            catch (Exception ex)
            {
                Look.Caught(ex);
            }
            Failsafe.Unwatch(Look.Part);
            return picked;
        }

        private static TabRecord? DrawTabs<T>(Rect baseRect, List<T> tabs, float minTabWidth, float maxTabWidth) where T : TabRecord
        {
            int count = tabs.Count;
            if (count == 0) return null;
            int rows = Mathf.Max(1, Mathf.CeilToInt(count * minTabWidth / baseRect.width));
            int perRow = Mathf.CeilToInt(count / (float)rows);
            TabRecord? picked = null;
            for (int row = 0, first = 0; row < rows && first < count; row++, first += perRow)
            {
                int inRow = Mathf.Min(perRow, count - first);
                float width = Mathf.Min(rows > 1 ? float.MaxValue : maxTabWidth, (baseRect.width - TabGap * (perRow - 1)) / perRow);
                float y = baseRect.y + row * TabRowStep;
                for (int i = 0; i < inRow; i++)
                {
                    T tab = tabs[first + i];
                    var rect = new Rect(Mathf.Round(baseRect.x + i * (width + TabGap)), y, Mathf.Floor(width), TabHeight);
                    bool selected = tab.Selected;
                    if (!tab.TutorTag.NullOrEmpty()) UIHighlighter.HighlightOpportunity(rect, tab.TutorTag);
                    MouseoverSounds.DoRegion(rect, SoundDefOf.Mouseover_Tab);
                    bool clicked = CoreWidgets.Button(rect, tab.label, on: selected);
                    // Vanilla greys the tabs with no search matches.
                    if (tab.labelColor.HasValue && !selected && Event.current.type == EventType.Repaint)
                        Rounded.Fill(rect, Faces.Fade(Theme.BG, 0.55f));
                    if (Mouse.IsOver(rect))
                    {
                        string tip = tab.GetTip();
                        if (!tip.NullOrEmpty()) TooltipHandler.TipRegion(rect, tip);
                    }
                    if (clicked && !selected)
                    {
                        picked = tab;
                        Action? action = tab.clickedAction;
                        Failsafe.Later(() =>
                        {
                            SoundDefOf.RowTabSelect.PlayOneShotOnCamera();
                            action?.Invoke();
                        });
                    }
                }
            }
            return picked;
        }

        public static bool ProjectCard(ref Rect rect, string label, Color bgColor, Color textColor, Color borderColor, Color unfilledBgColor,
            bool cacheHeight, float borderSize, bool doMouseoverSound, bool active, float fillPercent)
        {
            if (!Look.On)
                return Widgets.CustomButtonText(ref rect, label, bgColor, textColor, borderColor, unfilledBgColor, cacheHeight, borderSize, doMouseoverSound, active, fillPercent);
            if (Event.current.type == EventType.Repaint)
            {
                Failsafe.Watch();
                try
                {
                    DrawCard(rect, bgColor, borderColor, borderSize > 1f, fillPercent);
                }
                catch (Exception ex)
                {
                    Look.Caught(ex);
                }
                Failsafe.Unwatch(Look.Part);
            }
            if (doMouseoverSound) MouseoverSounds.DoRegion(rect);
            return active && Widgets.ButtonInvisible(rect, doMouseoverSound: false);
        }

        private static void DrawCard(Rect rect, Color fill, Color outline, bool thickOutline, float progress)
        {
            float hover = ThemeMotion.Hover(rect, CardHoverSalt, Mouse.IsOver(rect));
            // Vanilla's plain grey outline becomes a lighter edge of the card's own color; highlight outlines keep theirs.
            Color edge = outline == TexUI.DefaultBorderResearchColor ? Color.Lerp(Color.Lerp(Theme.BG, fill, 0.6f), Color.white, 0.2f) : outline;
            Rounded.BeginBatch();
            try
            {
                Rounded.Fill(rect, Theme.BG);
                float width = Mathf.Round(rect.width * Mathf.Clamp01(progress));
                if (width >= 1f)
                    Rounded.Fill(new Rect(rect.x, rect.y, width, rect.height), fill,
                        width >= rect.width - Rounded.Radius ? Corners.All : Corners.TopLeft | Corners.BottomLeft);
                if (hover > 0f)
                    Rounded.Fill(rect.ContractedBy(2f), new Color(1f, 1f, 1f, 0.06f * hover));
                Rounded.Border(rect, edge);
                if (thickOutline)
                    Rounded.Border(rect.ContractedBy(1f), Faces.Fade(edge, 0.8f));
            }
            finally
            {
                Rounded.EndBatch();
            }
            if (hover > 0f)
                CoreWidgets.EdgeGlow(rect, Color.Lerp(fill, Color.white, 0.3f));
        }

        public static void CardHoverHighlight(Rect rect)
        {
            if (!Look.On) Widgets.DrawLightHighlight(rect);
        }

        public static void SearchMatchHighlight(Rect rect, Color? color)
        {
            if (!Look.On)
            {
                Widgets.DrawStrongHighlight(rect, color);
                return;
            }
            if (Event.current.type != EventType.Repaint) return;
            Failsafe.Watch();
            try
            {
                Rounded.Fill(rect, Faces.Fade(Theme.TitleAccent, 0.45f));
            }
            catch (Exception ex)
            {
                Look.Caught(ex);
            }
            Failsafe.Unwatch(Look.Part);
        }

        public static bool StartButton(Rect rect, string label, bool drawBackground, bool doMouseoverSound, bool active, TextAnchor? overrideTextAnchor)
        {
            if (!Look.On) return Widgets.ButtonText(rect, label, drawBackground, doMouseoverSound, active, overrideTextAnchor);
            stopResearchLabel ??= "StopResearch".Translate().Resolve();
            bool clicked = false;
            Failsafe.Watch();
            try
            {
                Color accent = label == stopResearchLabel ? Theme.HighlightRed : Theme.HighlightGreen;
                if (doMouseoverSound) MouseoverSounds.DoRegion(rect);
                clicked = CoreWidgets.Button(rect, label, accent: accent, enabled: active, raised: true);
            }
            catch (Exception ex)
            {
                Look.Caught(ex);
            }
            Failsafe.Unwatch(Look.Part);
            return clicked;
        }

        public static void LockedHighlight(Rect rect)
        {
            if (!Look.On)
            {
                Widgets.DrawHighlight(rect);
                return;
            }
            if (Event.current.type != EventType.Repaint) return;
            Failsafe.Watch();
            try
            {
                Faces.Well(rect, Theme.HighlightGray);
            }
            catch (Exception ex)
            {
                Look.Caught(ex);
            }
            Failsafe.Unwatch(Look.Part);
        }

        public static Rect ProgressBar(Rect rect, float fillPercent, Texture2D fillTex, Texture2D bgTex, bool doBorder)
        {
            if (!Look.On) return Widgets.FillableBar(rect, fillPercent, fillTex, bgTex, doBorder);
            if (Event.current.type != EventType.Repaint) return rect;
            Failsafe.Watch();
            try
            {
                CoreWidgets.Gauge(rect, fillPercent, Theme.HighlightBlue);
            }
            catch (Exception ex)
            {
                Look.Caught(ex);
            }
            Failsafe.Unwatch(Look.Part);
            return rect;
        }
    }
}
