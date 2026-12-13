using UnityEngine;
using UnityEngine.Playables;

public class ChangeSceneView : MonoBehaviour
{
    [SerializeField] private PlayableDirector director;
    [SerializeField] private PlayableAsset interiorTimeline;
    [SerializeField] private PlayableAsset exteriorTimeline;

    [SerializeField] private PlayableAsset assemblyZoneTimeline;
    [SerializeField] private PlayableAsset assemblyZoneToInteriorTimeline;

    [SerializeField] private GameObject overviewPanel;
    [SerializeField] private GameObject interiorControls;
    [SerializeField] private GameObject zonePanel;


    public void ShowInterior()
    {
        PlayTimeline(interiorTimeline);
    }

    public void ShowExterior()
    {
        PlayTimeline(exteriorTimeline);
    }

    private void PlayTimeline(PlayableAsset timeline)
    {
        if (director == null || timeline == null)
        {
            Debug.LogError("Assign the Director and Timelines in the Inspector.");
            return;
        }

        director.Stop();
        director.playableAsset = timeline;
        director.time = 0;
        director.Play();
    }

    public void ShowAssemblyZone()
    {
        SetPanels(false, false, true);
        PlayTimeline(assemblyZoneTimeline);
    }

    public void ReturnToInterior()
    {
        SetPanels(false, true, false);
        PlayTimeline(assemblyZoneToInteriorTimeline);
    }

    private void SetPanels(bool showOverview, bool showInteriorControls, bool showZonePanel)
    {
        if (overviewPanel != null) overviewPanel.SetActive(showOverview);
        if (interiorControls != null) interiorControls.SetActive(showInteriorControls);
        if (zonePanel != null) zonePanel.SetActive(showZonePanel);
    }
}