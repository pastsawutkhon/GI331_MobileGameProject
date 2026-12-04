using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections.Generic;
using Solution;

public sealed class HospitalAudio : MonoBehaviour
{
    static HospitalAudio instance;
    AudioSource music, effects, motor;
    static UnityEngine.Audio.AudioMixerGroup sfxGroup;
    CameraSlot device;
    float charge = 1;
    Canvas hud;
    RectTransform panel;
    Image bar;
    Text label;
    int percent = -1;
    Selectable[] controls = new Selectable[64];
    readonly HashSet<Button> wired = new HashSet<Button>();
    public static bool HasPower => instance && instance.charge >= .01f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Boot()
    {
        instance = new GameObject("Hospital sound and camera power").AddComponent<HospitalAudio>();
        DontDestroyOnLoad(instance.gameObject);
        var musicPrefab = Resources.Load<GameObject>("HospitalAudio/GameplayMusic");
        instance.music = Instantiate(musicPrefab, instance.transform).GetComponent<AudioSource>();
        sfxGroup = instance.music.outputAudioMixerGroup.audioMixer.FindMatchingGroups("Master/SFX")[0];
        instance.motor = instance.Source("hum");
        instance.motor.volume = .24f;
        instance.effects = instance.Source(null);
        instance.BuildHud();
        SceneManager.sceneLoaded += instance.Loaded;
    }
    void OnDestroy() => SceneManager.sceneLoaded -= Loaded;
    public static AudioSource AddSfxSource(GameObject owner)
    {
        var source = owner.AddComponent<AudioSource>();
        source.outputAudioMixerGroup = sfxGroup;
        source.playOnAwake = false;
        return source;
    }

    AudioSource Source(string loop)
    {
        var source = AddSfxSource(gameObject);
        if (loop != null)
        {
            source.loop = true;
            source.clip = Resources.Load<AudioClip>("HospitalAudio/" + loop);
        }
        return source;
    }
    void Loaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name.Length == 7 && scene.name.StartsWith("Scene ", System.StringComparison.OrdinalIgnoreCase)
            && scene.name[6] >= '1' && scene.name[6] <= '6')
        {
            if (!music.isPlaying) { music.volume = 0; music.Play(); }
        }
        else if (mode == LoadSceneMode.Single)
        {
            music.Stop();
            charge = 1;
        }
        BindButtons();
    }
    public static void StopGameplayMusic()
    {
        if (instance && instance.music) instance.music.Stop();
    }

    static void Tap() => Play("tap");
    public static void Play(string key)
    {
        if (!instance || !instance.effects) return;
        var clip = Resources.Load<AudioClip>("HospitalAudio/" + key);
        if (clip) instance.effects.PlayOneShot(clip, key == "tap" ? .32f : .68f);
    }
    public static void CameraChanged(CameraSlot slot, bool active)
    {
        var i = instance;
        if (!i || !i.motor || (active ? i.device == slot : i.device != slot)) return;
        i.device = active ? slot : null;
        if (active) i.motor.Play(); else i.motor.Stop();
        Play(active ? "on" : "off");
    }
    void BindButtons()
    {
        if (controls.Length < Selectable.allSelectableCount)
            controls = new Selectable[Selectable.allSelectableCount * 2];
        int count = Selectable.AllSelectablesNoAlloc(controls);
        for (int j = 0; j < count; j++)
        {
            if (controls[j] is Button b && wired.Add(b) && !b.name.StartsWith("Key "))
                b.onClick.AddListener(Tap);
            controls[j] = null;
        }
        if (Time.frameCount % 120 == 0) wired.RemoveWhere(b => !b);
    }
    void LateUpdate()
    {
        BindButtons();
        float dt = device ? Time.unscaledDeltaTime : Mathf.Min(Time.unscaledDeltaTime, .25f);
        music.volume = Mathf.MoveTowards(music.volume,
            ChapterDialogue.Reading ? .06f : .14f, dt * .42f);
        charge = Mathf.Clamp01(charge + (device ? -dt / 20 : dt / 30));
        if (device && charge <= 0) device.DeactivateCamera();
        hud.enabled = device != null;
        if (!device) return;
        panel.anchoredPosition = new Vector2(0, -(Screen.height-Screen.safeArea.yMax)/hud.scaleFactor-155);
        bar.rectTransform.sizeDelta = new Vector2(104 * charge, 18);
        bar.color = charge < .2f ? new Color(1,.43f,.23f) : new Color(.64f,1,.78f);
        int value = Mathf.CeilToInt(100 * charge);
        if (percent != value) label.text = (percent = value) + "%";
    }
    Image Box(Transform parent, float x, float w, float h, Color tint)
    {
        var image = new GameObject("Battery", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent,false);
        image.raycastTarget = false;
        image.color = tint;
        image.rectTransform.sizeDelta = new Vector2(w,h);
        image.rectTransform.anchoredPosition = new Vector2(x,0);
        return image;
    }
    void BuildHud()
    {
        hud = new GameObject("Camera power", typeof(Canvas),typeof(CanvasScaler)).GetComponent<Canvas>();
        hud.transform.SetParent(transform,false);
        hud.renderMode = RenderMode.ScreenSpaceOverlay;
        hud.sortingOrder = 32000;
        var scaler = hud.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080,1920);
        panel = Box(hud.transform,0,246,52,new Color(.015f,.03f,.025f,.85f)).rectTransform;
        panel.anchorMin = panel.anchorMax = new Vector2(.5f,1);
        Box(panel,-47,116,30,Color.white);
        Box(panel,14,6,14,Color.white);
        Box(panel,-47,110,24,Color.black);
        bar = Box(panel,-99,104,18,Color.white);
        bar.rectTransform.pivot = new Vector2(0,.5f);
        label = new GameObject("Charge",typeof(RectTransform),typeof(Text)).GetComponent<Text>();
        label.transform.SetParent(panel,false);
        label.rectTransform.sizeDelta = new Vector2(94,48);
        label.rectTransform.anchoredPosition = new Vector2(68,0);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = 30;
        label.alignment = TextAnchor.MiddleCenter;
        label.raycastTarget = false;
        hud.enabled = false;
    }
}
