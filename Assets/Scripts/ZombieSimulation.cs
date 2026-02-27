using System.Collections.Generic;
using UnityEngine;

public class InfectionSimulation : MonoBehaviour
{
    [Header("Tiempo")]
    public float dayDuration = 1f;
    private float timer;
    private float day;

    [Header("Prefabs")]
    public GameObject personPrefab;

    private List<PersonData> people = new List<PersonData>();
    private List<GameObject> peopleObjects = new List<GameObject>();

    private int maxPopulation = 101; // 100 sanos + 1 inicial

    void Start()
    {
        Initialize();
        DrawView();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= dayDuration)
        {
            timer = 0;
            Simulate();
            DrawView();
        }
    }

    void Initialize()
    {
        day = 0;

        // Solo 1 zombie al inicio
        people.Add(new PersonData() { isZombie = true });

        Debug.Log("Dia: 0 - Personas: 1 - Zombies: 1");
    }

    void Simulate()
    {
        day++;

        List<PersonData> newPeople = new List<PersonData>();

        foreach (PersonData person in people)
        {
            if (person.isZombie && people.Count + newPeople.Count < maxPopulation)
            {
                newPeople.Add(new PersonData() { isZombie = true });
            }
        }

        people.AddRange(newPeople);

        Debug.Log("Dia: " + day +
                  " - Personas: " + people.Count +
                  " - Zombies: " + people.Count);

        if (people.Count >= maxPopulation)
        {
            Debug.Log("La ciudad ha sido completamente infectada.");
            enabled = false;
        }
    }

    void DrawView()
    {
        while (peopleObjects.Count < people.Count)
        {
            Vector2 pos = new Vector2(
                Random.Range(-8f, 8f),
                Random.Range(-4f, 4f)
            );

            GameObject newPerson = Instantiate(personPrefab, pos, Quaternion.identity);
            peopleObjects.Add(newPerson);
        }

        for (int i = 0; i < people.Count; i++)
        {
            SpriteRenderer sr = peopleObjects[i].GetComponent<SpriteRenderer>();
            sr.color = Color.red; // Todos son zombies
        }
    }
}

public class PersonData
{
    public bool isZombie = true;
}