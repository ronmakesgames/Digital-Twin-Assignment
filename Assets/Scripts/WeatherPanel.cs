using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class OpenMeteoResponse
{
    public CurrentWeather current;
}

[Serializable]
public class CurrentWeather
{
    public float temperature_2m;
    public int relative_humidity_2m;
    public int weather_code;
}

public class WeatherPanel : MonoBehaviour
{
    [Header("Location")]
    public float latitude = 28.6519f;
    public float longitude = 77.2315f;

    [Header("UI")]
    public TMP_Text temperatureText;
    public TMP_Text humidityText;
    public TMP_Text conditionText;
    public Image weatherIcon;

    [Header("Weather icons")]
    public Sprite clearIcon;
    public Sprite partlyCloudyIcon;
    public Sprite cloudyIcon;
    public Sprite fogIcon;
    public Sprite rainIcon;
    public Sprite snowIcon;
    public Sprite stormIcon;

    [Header("Refresh")]
    public float refreshIntervalMinutes = 5f;

    private IEnumerator Start()
    {
        while (true)
        {
            yield return FetchWeather();
            yield return new WaitForSeconds(refreshIntervalMinutes * 60f);
        }
    }

    private IEnumerator FetchWeather()
    {
        string lat = latitude.ToString(CultureInfo.InvariantCulture);
        string lon = longitude.ToString(CultureInfo.InvariantCulture);

        string url =
            "https://api.open-meteo.com/v1/forecast" +
            "?latitude=" + lat +
            "&longitude=" + lon +
            "&current=temperature_2m,relative_humidity_2m,weather_code" +
            "&temperature_unit=celsius&timezone=auto";

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                conditionText.text = "Weather unavailable";
                Debug.LogError("Weather request failed: " + request.error);
                yield break;
            }

            OpenMeteoResponse data =
                JsonUtility.FromJson<OpenMeteoResponse>(request.downloadHandler.text);

            if (data == null || data.current == null)
            {
                conditionText.text = "Weather data unavailable";
                Debug.LogError("Could not read the weather response.");
                yield break;
            }

            temperatureText.text =
                data.current.temperature_2m.ToString("0.#", CultureInfo.InvariantCulture) + " °C";

            humidityText.text =
                data.current.relative_humidity_2m + "%";

            conditionText.text =
                GetCondition(data.current.weather_code, out Sprite icon);

            if (weatherIcon != null)
            {
                if (icon != null)
                    weatherIcon.sprite = icon;

                weatherIcon.enabled = true;
            }
        }
    }

    private string GetCondition(int code, out Sprite icon)
    {
        if (code == 0)
        {
            icon = clearIcon;
            return "Clear sky";
        }

        if (code == 1 || code == 2)
        {
            icon = partlyCloudyIcon;
            return code == 1 ? "Mainly clear" : "Partly cloudy";
        }

        if (code == 3)
        {
            icon = cloudyIcon;
            return "Overcast";
        }

        if (code == 45 || code == 48)
        {
            icon = fogIcon;
            return "Fog";
        }

        if ((code >= 51 && code <= 67) || (code >= 80 && code <= 82))
        {
            icon = rainIcon;
            return "Rain";
        }

        if ((code >= 71 && code <= 77) || code == 85 || code == 86)
        {
            icon = snowIcon;
            return "Snow";
        }

        if (code >= 95)
        {
            icon = stormIcon;
            return "Thunderstorm";
        }

        icon = cloudyIcon;
        return "Unknown conditions";
    }

    public void ExitApplication()
    {
    Application.Quit();
    }
}