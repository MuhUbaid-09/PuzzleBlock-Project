using System.Collections.Generic;
using UnityEngine;

public class CongratulationWritings : MonoBehaviour
{
    public List<GameObject> writings;
    void Start()
    {
        GameEvents.ShowCongratulationsWriting += ShowCongratulationWritings;
    }

    void OnDisable()
    {
        GameEvents.ShowCongratulationsWriting -= ShowCongratulationWritings;
    }

    private void ShowCongratulationWritings()
    {
        int index = Random.Range(0, writings.Count);
        writings[index].SetActive(true);
    }
}
