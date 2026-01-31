using UnityEngine;
using System;

public class DayNightController : MonoBehaviour
{
    [Header("=== ʱ������ ===")]
    [Range(0, 24)] public float timeOfDay = 12f; // ��ǰʱ�䣨Сʱ��
    public float timeSpeed = 60f; // ʱ�����٣���ʵ1�� = ��ϷX�룩
    public bool isTimePaused = false;

    [Header("=== ��պ����� ===")]
    public SkyboxTimeSlot[] skyboxTimeSlots;

    [Serializable]
    public class SkyboxTimeSlot
    {
        [Tooltip("ʱ�������")]
        public string timeName;

        [Tooltip("��ʼʱ�䣨Сʱ��")]
        [Range(0, 24)]
        public float startHour = 6f;

        [Tooltip("����ʱ�䣨Сʱ��")]
        [Range(0, 24)]
        public float endHour = 18f;

        [Tooltip("��պв���")]
        public Material skyboxMaterial;

        [Tooltip("��Ч��ɫ")]
        public Color fogColor = Color.gray;

        [Tooltip("��Ч�ܶ�")]
        [Range(0, 0.1f)]
        public float fogDensity = 0.01f;

        [Tooltip("��������ɫ")]
        public Color ambientLight = Color.white;

        [Tooltip("̫��/������ɫ")]
        public Color lightColor = Color.white;

        [Tooltip("̫��/����ǿ��")]
        public float lightIntensity = 1f;

        [Tooltip("�Ƿ�������Ӱ")]
        public bool enableShadows = true;

        [Tooltip("��Ӱǿ��")]
        [Range(0, 1)]
        public float shadowStrength = 0.8f;
    }

    [Header("=== �ƹ����� ===")]
    public Light sunLight;    // ̫��������Դ��
    public Light moonLight;   // ������ҹ�䲹�⣩

    [Header("=== ������Ϣ ===")]
    [ReadOnly] public string currentTimeSlot = "";
    [ReadOnly] public string displayTime = "";
    [ReadOnly] public float transitionProgress = 0f;

    // ��ǰ����һ��ʱ��ε�����
    private int currentSlotIndex = -1;
    private int nextSlotIndex = -1;
    // private float transitionStartTime = 0f;
    private const float TRANSITION_DURATION = 300f; // ����ʱ�䣨��Ϸ������

    [Header("=== �������� ===")]
    public Gradient skyColorGradient;
    public Gradient lightColorGradient;

    [Header("=== ����Ч�� ===")]
    public bool enableStarfieldAtNight = true;
    public GameObject starsObject; // ������պл�����ϵͳ

    // ��չDayNightController
    [Header("����ϵͳ")]
    public WeatherType currentWeather = WeatherType.Clear;
    public float cloudCoverage = 0f; // 0-1

    public enum WeatherType
    {
        Clear,      // ����
        Cloudy,     // ����
        Foggy,      // ����
        Rainy,      // ����
        Snowy       // ѩ��
    }

    public void SetWeather(WeatherType weather)
    {
        currentWeather = weather;

        switch (weather)
        {
            case WeatherType.Foggy:
                RenderSettings.fogDensity *= 2f; // �������ܶ�
                break;
            case WeatherType.Rainy:
                // ����������ϵͳ
                // ���͹���ǿ��
                break;
        }
    }

    [System.Serializable]
    public class TimeSaveData
    {
        public float savedTimeOfDay;
        public float savedTimeSpeed;
        public bool savedIsPaused;
    }

    public TimeSaveData SaveTimeState()
    {
        return new TimeSaveData
        {
            savedTimeOfDay = timeOfDay,
            savedTimeSpeed = timeSpeed,
            savedIsPaused = isTimePaused
        };
    }

    public void LoadTimeState(TimeSaveData data)
    {
        timeOfDay = data.savedTimeOfDay;
        timeSpeed = data.savedTimeSpeed;
        isTimePaused = data.savedIsPaused;
        UpdateTimeOfDayEffects();
    }

    void Start()
    {
        // ��ʼ��ʱ���
        InitializeTimeSlots();

        // ���ó�ʼ״̬
        UpdateTimeOfDayEffects();

        // ������Ч
        RenderSettings.fog = true;

        // ���������Ч������ʼ����
        if (starsObject != null)
        {
            starsObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!isTimePaused)
        {
            // ����ʱ�䣨��ʵ1�� = timeSpeed��Ϸ�룩
            timeOfDay += Time.deltaTime * timeSpeed / 3600f;

            // ȷ��ʱ����0-24��Χ��
            if (timeOfDay >= 24f)
            {
                timeOfDay -= 24f;
                OnNewDay();
            }
            else if (timeOfDay < 0f)
            {
                timeOfDay += 24f;
            }

            // ����Ч��
            UpdateTimeOfDayEffects();
        }

        // ������ʾʱ�䣨����UI��
        UpdateDisplayTime();
    }

    void InitializeTimeSlots()
    {
        // ���û������ʱ��ۣ�����Ĭ������
        if (skyboxTimeSlots == null || skyboxTimeSlots.Length == 0)
        {
            skyboxTimeSlots = new SkyboxTimeSlot[4];

            // �峿��5:00 - 8:00��
            skyboxTimeSlots[0] = new SkyboxTimeSlot
            {
                timeName = "�峿",
                startHour = 5f,
                endHour = 8f,
                fogColor = new Color(0.7f, 0.8f, 0.9f, 1f), // ���
                fogDensity = 0.025f,
                ambientLight = new Color(0.3f, 0.4f, 0.5f),
                lightColor = new Color(1f, 0.85f, 0.7f), // ů��
                lightIntensity = 0.8f
            };

            // ���죨8:00 - 16:00��
            skyboxTimeSlots[1] = new SkyboxTimeSlot
            {
                timeName = "����",
                startHour = 8f,
                endHour = 16f,
                fogColor = new Color(0.9f, 0.95f, 1f, 1f), // ������
                fogDensity = 0.01f,
                ambientLight = Color.white,
                lightColor = Color.white,
                lightIntensity = 1.2f,
                enableShadows = true,
                shadowStrength = 0.8f
            };

            // �ƻ裨16:00 - 19:00��
            skyboxTimeSlots[2] = new SkyboxTimeSlot
            {
                timeName = "�ƻ�",
                startHour = 16f,
                endHour = 19f,
                fogColor = new Color(0.9f, 0.8f, 0.7f, 1f), // ů��
                fogDensity = 0.015f,
                ambientLight = new Color(1f, 0.9f, 0.8f),
                lightColor = new Color(1f, 0.6f, 0.4f), // �Ⱥ�
                lightIntensity = 0.7f
            };

            // ҹ����19:00 - 5:00��
            skyboxTimeSlots[3] = new SkyboxTimeSlot
            {
                timeName = "ҹ��",
                startHour = 19f,
                endHour = 5f,
                fogColor = new Color(0.1f, 0.1f, 0.2f, 1f), // ������
                fogDensity = 0.005f,
                ambientLight = new Color(0.1f, 0.1f, 0.2f),
                lightColor = new Color(0.8f, 0.9f, 1f), // ���¹�
                lightIntensity = 0.3f,
                enableShadows = false
            };
        }

        // ����ʱ��ۣ�����ʼʱ�䣩
        Array.Sort(skyboxTimeSlots, (a, b) => a.startHour.CompareTo(b.startHour));
    }

    void UpdateTimeOfDayEffects()
    {
        // 1. ����̫��/����λ��
        UpdateCelestialBodyPosition();

        // 2. ���ҵ�ǰ����һ��ʱ���
        FindCurrentAndNextTimeSlots();

        // 3. ������ɽ���
        CalculateTransitionProgress();

        // 4. Ӧ�û��Ч��
        if (currentSlotIndex >= 0 && nextSlotIndex >= 0)
        {
            ApplyBlendedEffects();
        }
        else if (currentSlotIndex >= 0)
        {
            ApplySingleTimeSlotEffect(currentSlotIndex);
        }

        // 5. ���½�����ɫ
        ApplyGradientColors();

        // 6. ����������ʾ
        UpdateStarfield();
    }

    void UpdateCelestialBodyPosition()
    {
        // ����̫��/�����Ƕ�
        // 0Сʱ = ̫�������·�����ҹ����12Сʱ = ̫�������Ϸ������磩
        float sunAngle = (timeOfDay / 24f) * 360f - 90f; // -90��0������·���ʼ

        // ����̫��λ��
        if (sunLight != null)
        {
            sunLight.transform.rotation = Quaternion.Euler(sunAngle, -30f, 0f);

            // ����ʱ������/����̫��
            bool isDayTime = timeOfDay > 6f && timeOfDay < 18f;
            sunLight.enabled = isDayTime;
        }

        // ��������λ�ã���̫���෴��
        if (moonLight != null)
        {
            float moonAngle = sunAngle + 180f;
            moonLight.transform.rotation = Quaternion.Euler(moonAngle, -30f, 0f);

            // ����ʱ������/��������
            bool isNightTime = timeOfDay <= 6f || timeOfDay >= 18f;
            moonLight.enabled = isNightTime;
        }
    }

    void FindCurrentAndNextTimeSlots()
    {
        currentSlotIndex = -1;
        nextSlotIndex = -1;

        for (int i = 0; i < skyboxTimeSlots.Length; i++)
        {
            SkyboxTimeSlot slot = skyboxTimeSlots[i];

            // ��������ҹ��ʱ��Σ���19:00-5:00��
            if (slot.startHour > slot.endHour)
            {
                // ʱ��ο�Խ��ҹ
                if (timeOfDay >= slot.startHour || timeOfDay < slot.endHour)
                {
                    currentSlotIndex = i;
                    // ��һ��ʱ����������е���һ������������һ����ص���һ��
                    nextSlotIndex = (i + 1) % skyboxTimeSlots.Length;
                    break;
                }
            }
            else
            {
                // ����ʱ���
                if (timeOfDay >= slot.startHour && timeOfDay < slot.endHour)
                {
                    currentSlotIndex = i;
                    // ��һ��ʱ����������е���һ������������һ����ص���һ��
                    nextSlotIndex = (i + 1) % skyboxTimeSlots.Length;
                    break;
                }
            }
        }

        // ���µ�����Ϣ
        if (currentSlotIndex >= 0)
        {
            currentTimeSlot = skyboxTimeSlots[currentSlotIndex].timeName;
        }
    }

    void CalculateTransitionProgress()
    {
        if (currentSlotIndex < 0 || nextSlotIndex < 0)
        {
            transitionProgress = 0f;
            return;
        }

        SkyboxTimeSlot currentSlot = skyboxTimeSlots[currentSlotIndex];
        SkyboxTimeSlot nextSlot = skyboxTimeSlots[nextSlotIndex];

        // ���㵱ǰʱ���ڵ�ǰʱ����еĽ���
        float currentTime = timeOfDay;
        float currentSlotEnd = currentSlot.endHour;

        // ��������ҹ�����
        if (currentSlot.startHour > currentSlot.endHour)
        {
            if (currentTime < currentSlot.startHour)
            {
                currentTime += 24f; // ����24Сʱ
            }
            if (currentSlotEnd < currentSlot.startHour)
            {
                currentSlotEnd += 24f;
            }
        }

        // ������ȣ�0��1֮�䣩
        float timeInCurrentSlot = currentTime - currentSlot.startHour;
        float slotDuration = currentSlotEnd - currentSlot.startHour;

        // ȷ����������Ч��Χ��
        transitionProgress = Mathf.Clamp01(timeInCurrentSlot / slotDuration);

        // ����ӽ�����ʱ�䣬��ʼ����һʱ��ι���
        float transitionStart = 1f - (TRANSITION_DURATION / (slotDuration * 3600f));
        if (transitionProgress > transitionStart)
        {
            // ������ɽ��ȣ�0��1��
            transitionProgress = (transitionProgress - transitionStart) / (1f - transitionStart);
        }
        else
        {
            transitionProgress = 0f; // ���ڹ�����
        }
    }

    void ApplyBlendedEffects()
    {
        SkyboxTimeSlot current = skyboxTimeSlots[currentSlotIndex];
        SkyboxTimeSlot next = skyboxTimeSlots[nextSlotIndex];

        // �����Ч��ɫ
        Color blendedFogColor = Color.Lerp(current.fogColor, next.fogColor, transitionProgress);
        RenderSettings.fogColor = blendedFogColor;

        // �����Ч�ܶ�
        float blendedFogDensity = Mathf.Lerp(current.fogDensity, next.fogDensity, transitionProgress);
        RenderSettings.fogDensity = blendedFogDensity;

        // ��ϻ�����
        Color blendedAmbient = Color.Lerp(current.ambientLight, next.ambientLight, transitionProgress);
        RenderSettings.ambientLight = blendedAmbient;

        // ��Ϲ�Դ��ɫ��ǿ��
        if (sunLight != null && sunLight.enabled)
        {
            Color blendedLightColor = Color.Lerp(current.lightColor, next.lightColor, transitionProgress);
            sunLight.color = blendedLightColor;

            float blendedIntensity = Mathf.Lerp(current.lightIntensity, next.lightIntensity, transitionProgress);
            sunLight.intensity = blendedIntensity;

            // �����Ӱ����
            if (transitionProgress > 0.5f && !next.enableShadows)
            {
                sunLight.shadows = LightShadows.None;
            }
            else if (transitionProgress <= 0.5f && current.enableShadows)
            {
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = Mathf.Lerp(current.shadowStrength,
                                                    next.enableShadows ? next.shadowStrength : 0f,
                                                    transitionProgress);
            }
        }

        // �������պв��ʣ�Ӧ��Lerp��ϣ���Ҫ֧��Lerp��Shader��
        if (current.skyboxMaterial != null && next.skyboxMaterial != null)
        {
            // ע�⣺��׼��պв��ʲ�֧��Lerp����Ҫ�Զ���Shader
            // ������л�����ʹ�ù���
            if (transitionProgress > 0.5f)
            {
                RenderSettings.skybox = next.skyboxMaterial;
            }
            else
            {
                RenderSettings.skybox = current.skyboxMaterial;
            }
        }
        else if (current.skyboxMaterial != null)
        {
            RenderSettings.skybox = current.skyboxMaterial;
        }

        // ����ȫ�ֹ���
        DynamicGI.UpdateEnvironment();
    }

    void ApplySingleTimeSlotEffect(int slotIndex)
    {
        SkyboxTimeSlot slot = skyboxTimeSlots[slotIndex];

        // Ӧ����պ�
        if (slot.skyboxMaterial != null)
        {
            RenderSettings.skybox = slot.skyboxMaterial;
        }

        // Ӧ����Ч
        RenderSettings.fogColor = slot.fogColor;
        RenderSettings.fogDensity = slot.fogDensity;

        // Ӧ�û�����
        RenderSettings.ambientLight = slot.ambientLight;

        // Ӧ�ù�Դ����
        if (sunLight != null && sunLight.enabled)
        {
            sunLight.color = slot.lightColor;
            sunLight.intensity = slot.lightIntensity;

            if (slot.enableShadows)
            {
                sunLight.shadows = LightShadows.Soft;
                sunLight.shadowStrength = slot.shadowStrength;
            }
            else
            {
                sunLight.shadows = LightShadows.None;
            }
        }

        // ����ȫ�ֹ���
        DynamicGI.UpdateEnvironment();
    }

    void ApplyGradientColors()
    {
        // ʹ��Gradient��ƽ����ɫ�仯�����÷�����
        float timePercent = timeOfDay / 24f;

        if (skyColorGradient != null)
        {
            // ����Ӧ�õ������Ч����
            // ���磺���ڴ�����������ɫ��
        }

        if (lightColorGradient != null && sunLight != null)
        {
            // ��Ϊ���ù�Դ��ɫ
            // sunLight.color = lightColorGradient.Evaluate(timePercent);
        }
    }

    void UpdateStarfield()
    {
        if (!enableStarfieldAtNight || starsObject == null) return;

        // ��ҹ����ʾ����
        bool isNight = timeOfDay >= 20f || timeOfDay <= 4f;

        if (isNight != starsObject.activeSelf)
        {
            starsObject.SetActive(isNight);
        }

        // ���Ը����¹�ǿ�ȵ�����������
        if (isNight && moonLight != null)
        {
            // ����ʱ���ǽϰ�������ʱ���ǽ���
            float moonPhase = Mathf.Abs(Mathf.Sin(timeOfDay * Mathf.PI / 12f));
            // ������Ե������ǲ��ʻ����ӵ�����
        }
    }

    void UpdateDisplayTime()
    {
        int hours = Mathf.FloorToInt(timeOfDay);
        int minutes = Mathf.FloorToInt((timeOfDay - hours) * 60f);
        displayTime = $"{hours:D2}:{minutes:D2}";
    }

    void OnNewDay()
    {
        // �µ�һ�쿪ʼ�����Դ����¼�
        Debug.Log("�µ�һ�쿪ʼ�ˣ�");

        // ���磺����NPC�ճ̡�ˢ�������
    }

    // ========== �����������ɴ������ű����ã�==========

    /// <summary>
    /// ������Ϸʱ��
    /// </summary>
    public void SetTime(float hour, float minute = 0f)
    {
        float newTime = hour + minute / 60f;
        if (newTime < 0f || newTime >= 24f)
        {
            Debug.LogWarning("ʱ��Ӧ��0-24֮��");
            return;
        }

        timeOfDay = newTime;
        UpdateTimeOfDayEffects();
    }

    /// <summary>
    /// ��ת���ض�ʱ���
    /// </summary>
    public void JumpToTimeSlot(string slotName)
    {
        for (int i = 0; i < skyboxTimeSlots.Length; i++)
        {
            if (skyboxTimeSlots[i].timeName == slotName)
            {
                // ��ת����ʱ��ε��м�
                float start = skyboxTimeSlots[i].startHour;
                float end = skyboxTimeSlots[i].endHour;

                if (start > end) end += 24f;

                timeOfDay = start + (end - start) / 2f;
                if (timeOfDay >= 24f) timeOfDay -= 24f;

                UpdateTimeOfDayEffects();
                return;
            }
        }

        Debug.LogWarning($"δ�ҵ�ʱ���: {slotName}");
    }

    /// <summary>
    /// ��ͣ/�ָ�ʱ��
    /// </summary>
    public void ToggleTimePause()
    {
        isTimePaused = !isTimePaused;
        Debug.Log(isTimePaused ? "ʱ������ͣ" : "ʱ���ѻָ�");
    }

    /// <summary>
    /// ����ʱ������
    /// </summary>
    public void SetTimeSpeed(float speed)
    {
        timeSpeed = Mathf.Max(0f, speed);
    }

    /// <summary>
    /// ��ȡ��ǰʱ�����Ϣ
    /// </summary>
    public SkyboxTimeSlot GetCurrentTimeSlot()
    {
        if (currentSlotIndex >= 0 && currentSlotIndex < skyboxTimeSlots.Length)
        {
            return skyboxTimeSlots[currentSlotIndex];
        }
        return null;
    }

    /// <summary>
    /// ��ȡ��ǰʱ�䣨24Сʱ�ƣ�
    /// </summary>
    public float GetCurrentTime()
    {
        return timeOfDay;
    }

    /// <summary>
    /// ��ȡ��ǰ�Ƿ��ǰ���
    /// </summary>
    public bool IsDayTime()
    {
        return timeOfDay > 6f && timeOfDay < 18f;
    }

    /// <summary>
    /// ��ȡ��ǰ�Ƿ���ҹ��
    /// </summary>
    public bool IsNightTime()
    {
        return timeOfDay <= 6f || timeOfDay >= 18f;
    }

    // ========== �༭������ ==========

#if UNITY_EDITOR
    void OnValidate()
    {
        // ��Inspector�и���ֵʱ����������Ч�������༭��ģʽ��
        if (Application.isPlaying)
        {
            UpdateTimeOfDayEffects();
        }
    }
#endif
}

// �������ԣ���Inspector����ʾֻ���ֶ�
public class ReadOnlyAttribute : PropertyAttribute { }

#if UNITY_EDITOR
[UnityEditor.CustomPropertyDrawer(typeof(ReadOnlyAttribute))]
public class ReadOnlyDrawer : UnityEditor.PropertyDrawer
{
    public override void OnGUI(Rect position, UnityEditor.SerializedProperty property, GUIContent label)
    {
        GUI.enabled = false;
        UnityEditor.EditorGUI.PropertyField(position, property, label, true);
        GUI.enabled = true;
    }
}
#endif