using UnityEngine; 
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class RPSGameManager:
MonoBehaviour
{
    public TMP_Text resultText;
    public TMP_Text computerChoiceText;
    public Image playerHand;
    public Image computerHand;
    public Sprite stoneSprite;
    public Sprite paperSprite;
    public Sprite cartoonStoneSprite;
    public Sprite computerStoneSprite;
    public Sprite scissorSprite;
    public HandShakeAnimation handAnimation;
    private bool isPlaying = false;
    public TMP_Text scoreText;
    private int playerScore = 0;
    private int computerScore = 0;
    
    public AudioSource audioSource;

    public AudioClip shakeSound;
    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip drawSound;
    public Animator playerHandAnimator;
    public Animator computerHandAnimator;

public void PlayGame(string player)
{
    if (isPlaying) return;

    StartCoroutine(PlayRound(player));
}

private IEnumerator PlayRound(string player)
{
    isPlaying = true;

    string[] choices = { "Stone", "Paper", "Scissor" };
    string computer = choices[Random.Range(0, choices.Length)];
    playerHand.sprite = cartoonStoneSprite;
    computerHandAnimator.Play("IDLE", 0, 0f);
    computerHand.sprite = computerStoneSprite;
    resultText.text = "Rock... Paper... Scissors!";
    computerChoiceText.text = "Computer Choice: ?";
    
    audioSource.PlayOneShot(shakeSound);

    yield return StartCoroutine(handAnimation.ShakeHands());

    audioSource.Stop();

    playerHandAnimator.SetTrigger("Play" + player);
    computerHandAnimator.SetTrigger("Play" + computer);
    computerChoiceText.text = "Computer Choice: " + computer;
    if (player == computer)
    {
        resultText.text = "Draw!";
        if (drawSound != null)
        {
            audioSource.PlayOneShot(drawSound);
        }
    }
    else if (
        (player == "Stone" && computer == "Scissor") ||
        (player == "Paper" && computer == "Stone") ||
        (player == "Scissor" && computer == "Paper")
    )
    
    {
        playerScore++;
        resultText.text = "You Win!";
        audioSource.PlayOneShot(winSound);
    }
    else
    {
        computerScore++;
        resultText.text = "You Lose!";
        audioSource.PlayOneShot(loseSound);
    }
    UpdateScore();

    // Result ko 5 seconds tak screen par rakho
    yield return new WaitForSeconds(3f);

    // Player ko cartoon Stone par reset karo
    playerHandAnimator.Play("IDLE", 0, 0f);
    playerHand.sprite = cartoonStoneSprite;

    // Computer ko starting Stone par reset karo
    computerHandAnimator.Play("IDLE", 0, 0f);
    computerHand.sprite = computerStoneSprite;

    // Next round ke liye ready
    resultText.text = "Choose your move!";
    computerChoiceText.text = "Computer Choice: ?";

    isPlaying = false;
}

    Sprite GetHandSprite(string choice)
    {
        switch (choice.ToLowerInvariant())
        {
            case "stone":
                return stoneSprite;

            case "paper":
                return paperSprite;

            case "scissor":
                return scissorSprite;

            default:
                return stoneSprite;
        }    
    }
    void UpdateScore()
    {
        scoreText.text = "Player:" + playerScore + "\nComputer :"+computerScore;
    }
    
    public void ResetScore()
    {
        if (isPlaying) return;

        playerScore = 0;
        computerScore = 0;

        UpdateScore();

        resultText.text = "Choose your move!";
        computerChoiceText.text = "Computer Choice: ?";

        playerHand.sprite = cartoonStoneSprite;
        computerHand.sprite = stoneSprite;
    }

}
