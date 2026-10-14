using System.Collections.Generic;
using UnityEngine;

public class Statted : MonoBehaviour
{
    public List<Stat> stats = new List<Stat>();

    public Stat Get(string statName) => stats.Find(s => s.name == statName);
}
