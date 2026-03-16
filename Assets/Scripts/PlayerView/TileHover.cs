using UnityEngine;

public class TileHover : MonoBehaviour
{
    private IHoverable currentHoveredObject = null;
    private Camera currentCamera;

    private void Update()
    {
        if (!currentCamera)
        {
            currentCamera = Camera.main;
            return;
        }

        RaycastHit info;
        Ray ray = currentCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out info))
        {
            if (info.transform.gameObject.GetComponent<IHoverable>() == null)
            {
                currentHoveredObject?.OnHoverExit();
                currentHoveredObject = null;
                return;
            }


            IHoverable hoverable = info.transform.GetComponent<IHoverable>();

            if (hoverable == currentHoveredObject)
            {
                return;
            }

            currentHoveredObject?.OnHoverExit();
            currentHoveredObject = hoverable;
            currentHoveredObject.OnHoverEnter();



        }
        else
        {
            currentHoveredObject?.OnHoverExit();
            currentHoveredObject = null;
        }

    }
}
