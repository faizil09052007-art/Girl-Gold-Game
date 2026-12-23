using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace CityAdventure.Editor
{
    public static class UIFactory
    {
        public static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }
        }

        public static Font GetDefaultFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }
            return font;
        }

        public static GameObject CreateCanvas(string name)
        {
            GameObject canvasObj = new GameObject(name);
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
            return canvasObj;
        }

        public static Text CreateText(Transform parent, string name, string text, int fontSize, Color color, TextAnchor alignment, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);

            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Text txt = obj.AddComponent<Text>();
            txt.font = GetDefaultFont();
            txt.text = text;
            txt.fontSize = fontSize;
            txt.color = color;
            txt.alignment = alignment;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;

            return txt;
        }

        public static Image CreateImage(Transform parent, string name, Color color, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);

            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Image img = obj.AddComponent<Image>();
            img.color = color;

            return img;
        }

        public static Button CreateButton(Transform parent, string name, string buttonText, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 sizeDelta, Color normalColor, Color textColor)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);

            RectTransform rt = btnObj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;

            Image img = btnObj.AddComponent<Image>();
            img.color = normalColor;

            Button btn = btnObj.AddComponent<Button>();
            ColorBlock colors = btn.colors;
            colors.normalColor = normalColor;
            colors.highlightedColor = normalColor * 1.25f;
            colors.pressedColor = normalColor * 0.8f;
            colors.selectedColor = normalColor * 1.15f;
            btn.colors = colors;

            // Child Text
            Text txt = CreateText(btnObj.transform, "Text", buttonText, 24, textColor, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            txt.fontStyle = FontStyle.Bold;

            return btn;
        }

        public static InstructionsUI BuildInstructionsModal(Transform parent)
        {
            // Panel Overlay
            Image overlay = CreateImage(parent, "Instructions_Panel", new Color(0.05f, 0.08f, 0.12f, 0.94f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            // Container Box
            Image box = CreateImage(overlay.transform, "Content_Box", new Color(0.12f, 0.16f, 0.22f, 1.0f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(850f, 680f));

            // Title
            Text title = CreateText(box.transform, "Title", "HOW TO PLAY", 36, new Color(1.0f, 0.84f, 0.2f), TextAnchor.MiddleCenter, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(700f, 60f));
            title.fontStyle = FontStyle.Bold;

            // Content Body
            string bodyText =
                "CONTROLS\n" +
                " • W, A, S, D : Move forward, backward, left, right\n" +
                " • Left Shift : Sprint / Run\n" +
                " • Space : Jump\n" +
                " • Mouse : Look around (Third-Person Camera)\n" +
                " • Escape : Pause Game\n\n" +
                "OBJECTIVE\n" +
                " • Explore the modern 3D city.\n" +
                " • Collect 25 Gold Coins scattered across streets, parks, and alleys.\n" +
                " • Avoid dangerous obstacles (barricades, electric traps, steam vents).\n" +
                " • Each obstacle hit reduces your health by 20%!\n" +
                " • Beware of the chasing Enemy AI — touching it causes instant death!\n" +
                " • Collect all 25 coins to win!";

            Text content = CreateText(box.transform, "Content", bodyText, 21, new Color(0.92f, 0.94f, 0.98f), TextAnchor.UpperLeft, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(740f, 380f));

            // Buttons
            Button playBtn = CreateButton(box.transform, "Btn_Play", "PLAY NOW", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(160f, 60f), new Vector2(240f, 55f), new Color(0.18f, 0.75f, 0.35f), Color.white);
            Button backBtn = CreateButton(box.transform, "Btn_Back", "BACK", new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(-160f, 60f), new Vector2(240f, 55f), new Color(0.4f, 0.45f, 0.5f), Color.white);

            InstructionsUI instrUI = overlay.gameObject.AddComponent<InstructionsUI>();
            instrUI.BindButtons(playBtn, backBtn, overlay.gameObject);

            overlay.gameObject.SetActive(false);
            return instrUI;
        }
    }
}
