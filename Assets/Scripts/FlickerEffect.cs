using UnityEngine;
using System.Collections;
using UnityEngine.Rendering;

public class FlickerEffect : MonoBehaviour
{
    public float scatterValue;
    public Volume bloom;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator Cycle()
    {
        yield return null;
    }
    public IEnumerator Flicker()
    {
        yield return null;
    }
}
