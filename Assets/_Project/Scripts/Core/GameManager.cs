using UnityEngine;
using AdventureGame.Player;

namespace AdventureGame.Core
{
    /// <summary>
    /// Core game manager managing player spawn/respawn, world state, and adventure reset.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Spawn Settings")]
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private PlayerController player;
        [SerializeField] private float voidDeathY = -25.0f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            if (player == null)
            {
                player = FindAnyObjectByType<PlayerController>();
            }
        }

        private void Update()
        {
            // Respawn player if fallen into void
            if (player != null && player.transform.position.y < voidDeathY)
            {
                RespawnPlayer();
            }

            // Quick reset hotkey for testing (R)
            if (Input.GetKeyDown(KeyCode.R))
            {
                RespawnPlayer();
            }
        }

        public void RespawnPlayer()
        {
            if (player == null) return;

            Vector3 targetPos = spawnPoint != null ? spawnPoint.position : new Vector3(0f, 2f, 0f);
            player.Teleport(targetPos);
            Debug.Log("<color=cyan>[GameManager]</color> Player respawned at safe location.");
        }
    }
}
