using System;
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    public int handSize = 4;

    private List<CardInstance> masterDeck;
    private List<CardInstance> drawPile = new List<CardInstance>();
    private List<CardInstance> discardPile = new List<CardInstance>();
    private List<CardInstance> hand = new List<CardInstance>();

    public IReadOnlyList<CardInstance> Hand => hand;
    public event Action OnHandChanged;

    public void InitDeck(List<CardInstance> playerDeck)
    {
        masterDeck = playerDeck;
        ResetForBattle();
    }

    public void ResetForBattle()
    {
        drawPile = new List<CardInstance>(masterDeck);
        Shuffle(drawPile);
        discardPile.Clear();
        hand.Clear();
        FillHand();
    }

    public void PlayCard(CardInstance card)
    {
        hand.Remove(card);
        discardPile.Add(card);
        FillHand();
    }

    private void FillHand()
    {
        while (hand.Count < handSize)
        {
            if (drawPile.Count == 0)
            {
                if (discardPile.Count == 0) break;
                drawPile = new List<CardInstance>(discardPile);
                discardPile.Clear();
                Shuffle(drawPile);
            }

            var card = drawPile[0];
            drawPile.RemoveAt(0);
            hand.Add(card);
        }

        OnHandChanged?.Invoke();
    }

    private void Shuffle(List<CardInstance> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
