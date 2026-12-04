using UnityEngine;

// Handles the random rewards and penalties given when the player opens a treasure chest.
public class TreasureChest : MonoBehaviour
{
    // Called when the player interacts with and opens the treasure chest.
    public void Open()
    {
        // Find the managers and player controller needed to apply the chest's effects.
        PlayerDeathManager deathManager =
            FindObjectOfType<PlayerDeathManager>();

        StarterAssets.FirstPersonController player =
            FindObjectOfType<StarterAssets.FirstPersonController>();

        TreasureMessageManager messageManager =
            FindObjectOfType<TreasureMessageManager>();

        // Randomly select one of the four possible chest outcomes.
        int reward = Random.Range(0, 4);

        // Apply the effect associated with the randomly selected outcome.
        switch (reward)
        {
            case 0:
                // Give the player an extra life if they have not reached the life limit.
                int oldLives = deathManager.LivesRemaining;
                deathManager.AddLife();

                // Check whether the player actually received an additional life.

                if (deathManager.LivesRemaining > oldLives)
                {
                    messageManager.ShowMessage("EXTRA LIFE! +1 LIFE");
                }
                else
                {
                    messageManager.ShowMessage("LIFE FULL! NO EXTRA LIFE");
                }
                break;

            case 1:
                // Remove one of the player's lives as a penalty.
                messageManager.ShowMessage("TRAP! YOU LOST A LIFE!");
                deathManager.RemoveLife();
                break;

            case 2:
                // Increase the player's movement speed for 10 seconds.
                messageManager.ShowMessage("SPEED BOOST! 10 SECONDS!");
                player.ApplySpeedEffect(1.5f, 10f);
                break;

            case 3:
                // Decrease the player's movement speed for 10 seconds.
                messageManager.ShowMessage("SLOWED DOWN! 10 SECONDS!");
                player.ApplySpeedEffect(0.5f, 10f);
                break;
        }

        // Remove the chest from the scene after it has been opened.
        Destroy(gameObject);
    }
}
