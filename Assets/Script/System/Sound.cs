using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Sound : MonoBehaviour
{
    [Header("Mixer")]
    public AudioMixer mixer;

    [Header("Music")]
    public Slider musicSlider;
    public GameObject musicRedX;   // กากบาทแดง (ลูกของไอคอน)

    [Header("SFX")]
    public Slider sfxSlider;
    public GameObject sfxRedX;

    const float MinVol = 0.0001f;  // = -80 dB

    // static = ค่าเดียวใช้ร่วมกันทุกซีน ไม่หายตอนโหลดซีนใหม่
    public static float MusicGain => musicMuted ? 0 : musicVol;
    public static float EffectsGain => sfxMuted ? 0 : sfxVol;
    static float musicVol = 1f;
    static float sfxVol = 1f;
    static bool musicMuted = false;
    static bool sfxMuted = false;

    void Awake()
    {
        Refresh();   // ทุกซีนที่มีสคริปต์นี้ จะตั้ง Mixer + Slider + กากบาท ให้ตรงค่ากลางทันที
    }

    // ===== ผูกกับ Slider -> On Value Changed =====
    public void ChangeMusicVolume()
    {
        musicVol = Mathf.Max(MinVol, musicSlider.value);
        musicMuted = false;          // ลาก slider = เปิดเสียง กากบาทหาย
        Refresh();
    }

    public void ChangeSFXVolume()
    {
        sfxVol = Mathf.Max(MinVol, sfxSlider.value);
        sfxMuted = false;
        Refresh();
    }

    // ===== ผูกกับปุ่มไอคอน -> On Click =====
    public void ToggleMusicMute()
    {
        musicMuted = !musicMuted;    // กดครั้งแรก mute / กดอีกครั้ง เสียงกลับค่าเดิม
        Refresh();
    }

    public void ToggleSFXMute()
    {
        sfxMuted = !sfxMuted;
        Refresh();
    }

    // ===== อัปเดตทุกอย่างให้ตรงกัน =====
    void Refresh()
    {
        float m = musicMuted ? MinVol : musicVol;
        float s = sfxMuted ? MinVol : sfxVol;

        // ขยับ slider โดยไม่ยิง event วนกลับมาทับค่า
        if (musicSlider != null) musicSlider.SetValueWithoutNotify(m);
        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(s);

        if (mixer != null)
        {
            mixer.SetFloat("MusicVolume", Mathf.Log10(m) * 20f);
            mixer.SetFloat("SFXVolume", Mathf.Log10(s) * 20f);
        }

        if (musicRedX != null) musicRedX.SetActive(musicMuted);
        if (sfxRedX != null) sfxRedX.SetActive(sfxMuted);
    }
}
