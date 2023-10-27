using System;
using System.Collections.Generic;
using Game.Core.UI;
using Game.Enums;
using Game.UI.Hud;
using UnityEngine;

public class WorldCanvasHudFactory : MonoBehaviour, IHudFactory
{
    [SerializeField]
    private List<BaseHud> _huds;

    [SerializeField]
    private List<Transform> _parent;

    public HudOrientation Orientation { get; set; }

    public void Create(Mediator hud)
    {
        var fileName = hud.GetType().Name.Replace("HudMediator", "");

        var hudPrefab = _huds.Find((hud) => hud.gameObject.name == fileName);

        if (null == hudPrefab)
        {
            throw new Exception("Not found " + fileName);
        }

        var parent = _parent.Find((point) => point.gameObject.name == fileName);

        var hudView = GameObject.Instantiate(hudPrefab, parent);
        hud.Mediate(hudView);
        hud.InternalShow();
    }
}
