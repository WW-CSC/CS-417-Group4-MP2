using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

namespace Yunfan
{
    public class Progression : MonoBehaviour
    {
        public static Progression Instance { get; private set; }

        public GameObject market;
        public GameObject broccoliBag;
        public GameObject[] lateSeedBags;
        public GameObject hammer;
        public GameObject axe;
        public GameObject fertilizerBin;
        public TMP_Text goalText;
        public GameObject cardPrefab;
        public GameObject practiceRock;

        const int HarvestGoal = 2;
        const int CoinGoal = 15;
        const int StoneGoal = 2;
        const int WoodGoal = 2;
        const int FiberGoal = 3;
        const float RevealDelay = 3f;
        const float CardTime = 5f;
        const int TipAmount = 5;

        public bool MarketOpen { get; private set; }
        public bool RanchHelp { get; private set; }
        public int Harvests { get; private set; }

        bool t2, t3, t4, t5;
        bool firstSale;
        int coins, stone, wood, fiber;

        WildSpawner spawner;
        readonly Queue<(string title, string body, Action reveal)> cards = new();
        bool showingCards;
        readonly HashSet<ResourceType> unlocked = new()
        {
            ResourceType.CarrotSeed, ResourceType.Carrot, ResourceType.Apple, ResourceType.Fiber
        };

        public event Action UnlocksChanged;

        public bool IsUnlocked(ResourceType type) => unlocked.Contains(type);

        void Unlock(params ResourceType[] types)
        {
            foreach (ResourceType t in types) unlocked.Add(t);
            UnlocksChanged?.Invoke();
        }

        void Awake()
        {
            Instance = this;
            spawner = GetComponent<WildSpawner>();
        }

        void Start()
        {
            PlayerResources.Instance.Added += OnAdded;
            RefreshGoals();
        }

        void OnDestroy()
        {
            if (PlayerResources.Instance != null) PlayerResources.Instance.Added -= OnAdded;
        }

        void OnAdded(ResourceType type, int amount)
        {
            switch (type)
            {
                case ResourceType.Broccoli:
                case ResourceType.Carrot:
                case ResourceType.Cauliflower:
                case ResourceType.Corn:
                case ResourceType.Sunflower:
                    Harvests++;
                    break;
                case ResourceType.Coin: coins += amount; break;
                case ResourceType.Stone: stone += amount; break;
                case ResourceType.Wood: wood += amount; break;
                case ResourceType.Fiber: fiber += amount; break;
            }
            if (type == ResourceType.Coin && !firstSale)
            {
                firstSale = true;
                PlayerResources.Instance.Add(ResourceType.Coin, TipAmount);
                Hint.ShowAt(market.transform.position + Vector3.up * 1.6f,
                    $"Your first sale! Here's a {TipAmount} Coin tip\nUse it to buy something you want!");
            }
            CheckThresholds();
        }

        void CheckThresholds()
        {
            // T1: harvest 2 crops -> Market + Broccoli (A), Hammer + Axe (B)
            if (!MarketOpen && Harvests >= HarvestGoal)
            {
                MarketOpen = true;
                Reveal("Market",
                    "Your trading stall. Press a button to make a trade: sell crops for Coin, or spend Coin on seeds. Broccoli seeds are now in stock.",
                    () =>
                    {
                        Unlock(ResourceType.Coin, ResourceType.BroccoliSeed, ResourceType.Broccoli);
                        market.SetActive(true);
                        broccoliBag.SetActive(true);
                    });
                Reveal("Hammer & Axe",
                    "Swing the hammer at boulders to break them into Stone, and the axe at trees to chop them into Wood. Try the hammer on the small cracked rock next to it!",
                    () =>
                    {
                        Unlock(ResourceType.Stone, ResourceType.Wood);
                        hammer.SetActive(true);
                        axe.SetActive(true);
                        practiceRock.SetActive(true);
                    });
            }

            // T2: earn 15 Coin -> 3 more seed bags
            if (MarketOpen && !t2 && coins >= CoinGoal)
            {
                t2 = true;
                Reveal("New Seeds",
                    "Cauliflower, Corn and Sunflower seed bags are ready. Touch a soil plot with a bag to plant. Pricier seeds sell for more Coin.",
                    () =>
                    {
                        Unlock(ResourceType.CauliflowerSeed, ResourceType.CornSeed, ResourceType.SunflowerSeed,
                               ResourceType.Cauliflower, ResourceType.Corn, ResourceType.Sunflower);
                        foreach (GameObject bag in lateSeedBags) bag.SetActive(true);
                    });
            }

            // T3: collect 2 Stone + 2 Wood -> sprinkler build pad
            if (MarketOpen && !t3 && stone >= StoneGoal && wood >= WoodGoal)
            {
                t3 = true;
                Reveal("Sprinkler Build Spot",
                    "A grey build pad has appeared on your farm. Hit it with the hammer (2 Stone + 2 Wood) to build a sprinkler that waters the 4 plots next to it.",
                    () => spawner.PlacePads());
            }

            // T4: collect 3 Fiber -> fertilizer barrel
            if (!t4 && fiber >= FiberGoal)
            {
                t4 = true;
                Reveal("Fertilizer",
                    "Grab the barrel to get a fertilizer ball (uses 1 Fertilizer). Touch it on a crop to boost its Nutrition so it grows faster.",
                    () =>
                    {
                        Unlock(ResourceType.Fertilizer);
                        fertilizerBin.SetActive(true);
                    });
            }

            RefreshGoals();
        }

        // T5: first sprinkler built -> Ranch Help
        public void SprinklerBuilt()
        {
            if (!t3 || t5) return;
            t5 = true;
            Reveal("Ranch Help",
                "Your farm and the ranch now work together: animal medicine heals crops, ranch water fills sprinklers, and the Market buys Milk, Eggs and Wool.",
                () =>
                {
                    RanchHelp = true;
                    UnlocksChanged?.Invoke();
                });
            RefreshGoals();
        }

        void RefreshGoals()
        {
            var sb = new StringBuilder("<b>Next Goal</b>\n");
            if (!MarketOpen)
                sb.AppendLine($"Harvest {HarvestGoal} crops ({Mathf.Min(Harvests, HarvestGoal)}/{HarvestGoal})");
            if (MarketOpen && !t2)
                sb.AppendLine($"Earn {CoinGoal} Coin ({Mathf.Min(coins, CoinGoal)}/{CoinGoal})");
            if (MarketOpen && !t3)
                sb.AppendLine($"Collect {StoneGoal} Stone + {WoodGoal} Wood ({Mathf.Min(stone, StoneGoal)}/{StoneGoal}, {Mathf.Min(wood, WoodGoal)}/{WoodGoal})");
            if (t3 && !t5)
                sb.AppendLine("Build a sprinkler on the grey pad");
            if (!t4)
                sb.AppendLine($"Collect {FiberGoal} Fiber ({Mathf.Min(fiber, FiberGoal)}/{FiberGoal})");
            if (t2 && t5 && t4)
                sb.AppendLine("All goals complete!");

            goalText.text = sb.ToString();
            goalText.gameObject.SetActive(true);
        }

        void Reveal(string title, string body, Action reveal)
        {
            cards.Enqueue(("Unlocked: " + title, body, reveal));
            if (!showingCards) StartCoroutine(ShowCards());
        }

        public void Announce(string title, string body)
        {
            cards.Enqueue((title, body, null));
            if (!showingCards) StartCoroutine(ShowCards());
        }

        IEnumerator ShowCards()
        {
            showingCards = true;
            while (cards.Count > 0)
            {
                var (title, body, reveal) = cards.Dequeue();
                GameObject card = CreateCard(title, body);
                yield return new WaitForSeconds(RevealDelay);
                reveal?.Invoke();
                yield return new WaitForSeconds(CardTime - RevealDelay);
                Destroy(card);
            }
            showingCards = false;
        }

        GameObject CreateCard(string title, string body)
        {
            Transform cam = Camera.main != null ? Camera.main.transform : transform;
            Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            forward.Normalize();

            GameObject card = Instantiate(cardPrefab, cam.position + forward * 1.5f, Quaternion.LookRotation(forward));
            card.GetComponentInChildren<TMP_Text>().text =
                $"<size=160%><color=#FFD84D><b>{title}</b></color></size>\n{body}";
            return card;
        }
    }
}