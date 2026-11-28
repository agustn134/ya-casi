using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Controles táctiles del nivel 4. Solo se crean en dispositivos móviles (Application.isMobilePlatform);
/// el teclado, el mando y el navegador de escritorio no cambian. Dirección y correr reutilizan TouchGameControls.
/// </summary>
public sealed class LevelFourTouchControls : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    /// <summary>Verdadero mientras se mantiene pulsado el botón Sigilo (equivale a Ctrl).</summary>
    public static bool Sneak;

    public static void Build(Transform hud)
    {
        Vector2[] dirs = { Vector2.left, Vector2.right, Vector2.up, Vector2.down };
        string[] captions = { "A", "D", "W", "S" };
        Vector2[] places = { new Vector2(-820, -190), new Vector2(-580, -190), new Vector2(-700, -80), new Vector2(-700, -300) };
        for (int i = 0; i < dirs.Length; i++)
        {
            var b = Make(hud, captions[i], places[i], new Vector2(100, 90), 26, () => { });
            b.gameObject.AddComponent<TouchGameControls>().direction = dirs[i];
        }
        var run = Make(hud, "Correr", new Vector2(440, -190), new Vector2(250, 90), 24, () => { });
        run.gameObject.AddComponent<TouchGameControls>().sprint = true;
        Make(hud, "Acción", new Vector2(730, -190), new Vector2(250, 90), 24, Interact);
        Make(hud, "Golpear", new Vector2(440, -80), new Vector2(250, 90), 24, () => Strike(false));
        Make(hud, "Empujar", new Vector2(730, -80), new Vector2(250, 90), 24, () => Strike(true));
        var sneak = Make(hud, "Sigilo", new Vector2(585, 30), new Vector2(250, 90), 24, () => { });
        sneak.gameObject.AddComponent<LevelFourTouchControls>();
    }

    static Button Make(Transform parent, string caption, Vector2 position, Vector2 size, float font, UnityEngine.Events.UnityAction action)
    {
        var button = U2Presentation.Button(parent, caption, position, action);
        button.GetComponent<RectTransform>().sizeDelta = size;
        var text = button.GetComponentInChildren<TMP_Text>();
        if (text != null) { text.fontSize = font; text.rectTransform.sizeDelta = size - new Vector2(10, 10); }
        return button;
    }

    // Misma condición que usa el teclado: sin pausa y solo cuando el jugador puede moverse.
    static bool CanAct(out LevelFourIntro intro)
    {
        intro = LevelFourIntro.Active;
        if (intro == null || intro.Paused) return false;
        var mission = intro.GetComponent<LevelFourMission>();
        return intro.CurrentBeat == LevelFourIntro.Beat.Alley || (mission != null && mission.CanMove);
    }

    // Equivale a pulsar E: avanza el diálogo de la introducción e interactúa en la misión.
    static void Interact()
    {
        var intro = LevelFourIntro.Active;
        if (intro == null || intro.Paused) return;
        intro.Advance();
        LevelFourMission.Active?.Interact();
    }

    static void Strike(bool shove)
    {
        if (!CanAct(out var intro)) return;
        var motor = intro.player != null ? intro.player.GetComponent<LevelFourMotor>() : null;
        if (motor != null) motor.Attack(shove);
    }

    public void OnPointerDown(PointerEventData e) { Sneak = true; }
    public void OnPointerUp(PointerEventData e) { Sneak = false; }
    public void OnPointerExit(PointerEventData e) { Sneak = false; }
    void OnApplicationFocus(bool focused) { if (!focused) Sneak = false; }
    void OnApplicationPause(bool paused) { if (paused) Sneak = false; }
    void OnDisable() { Sneak = false; }
}
