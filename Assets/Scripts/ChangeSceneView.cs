using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

[Serializable]
public class StringUnityEvent : UnityEvent<string> { }

public class ChangeSceneView : MonoBehaviour
{
    [Header("Timeline")]
    [SerializeField] private PlayableDirector director;
    [SerializeField] private PlayableAsset interiorTimeline;
    [SerializeField] private PlayableAsset exteriorTimeline;
    [SerializeField] private PlayableAsset assemblyZoneTimeline;
    [SerializeField] private PlayableAsset assemblyZoneToInteriorTimeline;

    [Header("View panels")]
    [SerializeField] private GameObject overviewPanel;
    [SerializeField] private GameObject interiorPanel;
    [SerializeField] private GameObject zonePanel;
    [SerializeField] private GameObject cctvPanel;

    [Header("CCTV cameras")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera cctvCamera;
    [SerializeField] private string cctvFeedId = "CCTV_Entrance";

    [Header("Web interface event")]
    [SerializeField]
    private StringUnityEvent ON_CameraFeed_CLICK =
        new StringUnityEvent();

    private enum ViewMode
    {
        Overview,
        Interior,
        AssemblyZone,
        CCTV
    }

    private ViewMode currentView = ViewMode.Overview;
    private ViewMode viewBeforeCCTV = ViewMode.Overview;
    private bool cctvViewActive;

    private void Awake()
    {
        ShowPanels(ViewMode.Overview);

        // Start in the main view. Keep the CCTV GameObject active so its
        // Camera component can be enabled when the user switches views.
        if (mainCamera != null)
            mainCamera.enabled = true;

        if (cctvCamera != null)
        {
            cctvCamera.gameObject.SetActive(true);
            cctvCamera.enabled = false;
        }
    }

    public void ShowInterior()
    {
        if (PlayTimeline(interiorTimeline))
            ShowPanels(ViewMode.Interior);
    }

    public void ShowExterior()
    {
        if (PlayTimeline(exteriorTimeline))
            ShowPanels(ViewMode.Overview);
    }

    public void ShowAssemblyZone()
    {
        if (PlayTimeline(assemblyZoneTimeline))
            ShowPanels(ViewMode.AssemblyZone);
    }

    public void ReturnToInterior()
    {
        if (PlayTimeline(assemblyZoneToInteriorTimeline))
            ShowPanels(ViewMode.Interior);
    }

    public void ToggleCCTVView()
    {
        if (mainCamera == null || cctvCamera == null)
        {
            Debug.LogError("Assign both cameras in the Inspector.");
            return;
        }

        if (!cctvViewActive)
        {
            viewBeforeCCTV = currentView;

            mainCamera.enabled = false;
            cctvCamera.gameObject.SetActive(true);
            cctvCamera.enabled = true;

            cctvViewActive = true;
            ShowPanels(ViewMode.CCTV);

            ON_CameraFeed_CLICK?.Invoke(cctvFeedId);
            Debug.Log("ON_CameraFeed_CLICK: " + cctvFeedId);
        }
        else
        {
            cctvCamera.enabled = false;
            mainCamera.enabled = true;

            cctvViewActive = false;
            ShowPanels(viewBeforeCCTV);
        }
    }

    private bool PlayTimeline(PlayableAsset timeline)
    {
        if (director == null || timeline == null)
        {
            Debug.LogError("Assign the Director and required Timeline in the Inspector.");
            return false;
        }

        director.Stop();
        director.playableAsset = timeline;
        director.time = 0;
        director.Play();

        return true;
    }

    private void ShowPanels(ViewMode view)
    {
        currentView = view;

        if (overviewPanel != null)
            overviewPanel.SetActive(view == ViewMode.Overview);

        if (interiorPanel != null)
            interiorPanel.SetActive(view == ViewMode.Interior);

        if (zonePanel != null)
            zonePanel.SetActive(view == ViewMode.AssemblyZone);

        if (cctvPanel != null)
            cctvPanel.SetActive(view == ViewMode.CCTV);
    }
}