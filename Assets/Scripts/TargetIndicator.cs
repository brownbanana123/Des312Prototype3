using Unity.VisualScripting;
using UnityEngine;

public class TargetIndicator : MonoBehaviour
{
    public Transform targetPosition;
    public float hideIndicator;
    void Update() //this scripts from indie nuggets tutorial for arrow indicator
    {
        var dir = targetPosition.position - transform.position;

        if (dir.magnitude < hideIndicator)
        {
            SetChildrenActive(false);
        }
        else 
        {
            SetChildrenActive(true);
        }


        var angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    void SetChildrenActive(bool value) 
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(value);
        }
    }
}
