using UnityEngine;
using UnityEngine.UI;

public class PartyMemberUI : MonoBehaviour
{
    [SerializeField] Text nameText;
    [SerializeField] Text levelText;
    [SerializeField] HPBar hpBar;
    [SerializeField] Image iconImage;

    [SerializeField] Color swapColor;

    [SerializeField] Color highlightedColor;

    Pokemon _pokemon;

    public void SetData(Pokemon pokemon)
    {
        _pokemon = pokemon;

        nameText.text = pokemon.Base.PokemonName;
        levelText.text = "Lvl " + pokemon.Level;
        hpBar.SetHP((float)pokemon.HP / pokemon.MaxHp);

        if (pokemon.Base.IconSprite != null)
        {
            iconImage.sprite = pokemon.Base.IconSprite;
            iconImage.enabled = true;
        }
        else
        {
            iconImage.enabled = false;
        }
    }

    public void SetSelected(bool selected, bool isSwapSource = false)
    {
        if (selected)
        {
            nameText.color = highlightedColor;
        }
        else if (isSwapSource)
        {
            nameText.color = swapColor;
        }
        else
        {
            nameText.color = Color.black;
        }
    }
}
