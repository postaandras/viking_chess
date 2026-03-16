using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.UI.GridLayoutGroup;

public class TileView : MonoBehaviour, IHoverable
{
    [SerializeField] GameObject active_graphics;
    [SerializeField] GameObject highlight_graphics;
    [SerializeField] GameObject hover_graphics;
    [SerializeField] GameObject corner_graphics;

    public bool IsSelectable { get; set; }
    public bool IsCorner { get; set; }
    public  Tile Tile { get; set; }


    void Start()
    {
        ResetHighlight();
    }

    public void Highlight()
    {
        active_graphics.SetActive(false);
        corner_graphics.SetActive(false);
        highlight_graphics.SetActive(true);
        IsSelectable = true;
    }

    public void ResetHighlight()
    {
        active_graphics.SetActive(true);
        highlight_graphics.SetActive(false);
        hover_graphics.SetActive(false);
        IsSelectable = false;
    }



    public void OnHoverEnter()
    {
        if (IsSelectable) hover_graphics.SetActive(true);
    }

    public void OnHoverExit()
    {
        if (this == null) return;
        hover_graphics.SetActive(false);
    }
    public void SetCorner()
    {
        IsCorner = true;
        IsSelectable = false;
        active_graphics.SetActive(false);
        corner_graphics.SetActive(true);
        active_graphics = corner_graphics;
        active_graphics.SetActive(true);

    }
}
