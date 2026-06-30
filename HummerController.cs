using UnityEngine;

public class HammerController : MonoBehaviour
{
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray =
                Camera.main.ScreenPointToRay(
                    Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log(hit.collider.name);

                Mole mole = hit.collider.GetComponent<Mole>();

                if (mole != null)
                {
                    mole.Hit();
                }

            }
        }
    }
}