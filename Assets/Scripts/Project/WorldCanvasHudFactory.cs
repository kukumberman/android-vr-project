using System;
using System.Collections.Generic;
using Game.Core.UI;
using Game.Enums;
using Game.UI.Hud;
using UnityEngine;

public class WorldCanvasHudFactory : MonoBehaviour, IHudFactory
{
    private const string kHudsPath = "Huds/{0}";

    [SerializeField]
    private GameObject _worldEmptyCanvasPrefab;

    [SerializeField]
    private List<Transform> _parent;

    public HudOrientation Orientation { get; set; }

    public void Create(Mediator hud)
    {
        var fileName = hud.GetType().Name.Replace("HudMediator", "");

        var hudPrefab = Resources.Load<BaseHud>(string.Format(kHudsPath, fileName));

        if (null == hudPrefab)
        {
            throw new Exception("Not found " + fileName);
        }

        var parent = _parent.Find((point) => point.gameObject.name == fileName);

        // existing prefab do not contains canvas with world render mode on it
        // so we should:
        // 1. create world canvas container (only once to avoid memory leaks)
        // 2. attach it to spawn point and then attach new hud instance to created canvas

        if (hudPrefab.GetComponent<Canvas>() == null)
        {
            if (parent.childCount == 0)
            {
                var canvasContainer = Instantiate(_worldEmptyCanvasPrefab, parent);
                parent = canvasContainer.transform;
            }
            else
            {
                parent = parent.GetChild(0);
            }
        }

        var hudView = GameObject.Instantiate(hudPrefab, parent);
        hud.Mediate(hudView);
        hud.InternalShow();
    }
}
