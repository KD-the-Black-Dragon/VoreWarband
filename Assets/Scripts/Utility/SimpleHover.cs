// Modified for the VoreWar mercenary-company conversion.
// 2026-11-28: Resolve spaced trait names while hovering.
// See CHANGES.md and License.txt for the fork change record and GPL-3.0 terms.
using TMPro;
using UnityEngine;

public class SimpleHover : MonoBehaviour
{
    public TextMeshProUGUI InfoText;

    private void Update()
    {
        if (gameObject.activeInHierarchy == false)
            return;

        int wordIndex = TMP_TextUtilities.FindIntersectingWord(InfoText, Input.mousePosition, null);

        if (wordIndex > -1)
        {
            string[] words = new string[5];
            for (int i = 0; i < 5; i++)
            {
                if (wordIndex - 2 + i < 0 || wordIndex - 2 + i >= InfoText.textInfo.wordCount || InfoText.textInfo.wordInfo[wordIndex - 2 + i].characterCount < 1)
                {
                    words[i] = string.Empty;
                    continue;
                }
                words[i] = InfoText.textInfo.wordInfo[wordIndex - 2 + i].GetWord();
            }
            Traits hoveredTrait;
            if (HoveringTooltip.TryHoveredTrait(InfoText, wordIndex, out hoveredTrait))
                words[2] = TraitsMethods.DisplayName(hoveredTrait);
            State.GameManager.HoveringTooltip.UpdateInformationTraitsOnly(words);
        }

    }

}
