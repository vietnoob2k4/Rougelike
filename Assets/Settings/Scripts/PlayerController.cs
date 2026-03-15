using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private BoardManager m_Board;
    private Vector2Int m_CellPosition;
    private bool m_IsGameOver;
    public float MoveSpeed = 5.0f;

    private bool m_IsMoving;
    private Vector3 m_MoveTarget;
    private bool immediate;
    private Animator m_Animator;
    private AudioSource m_AudioSource;

    public Vector2Int Cell => m_CellPosition;
    public AudioClip[] AttackSounds;
    public AudioClip[] EatSounds;
    public AudioClip[] FootstepSounds;
    public AudioClip[] DownSounds;


    public void Spawn(BoardManager boardManager, Vector2Int cell)
    {
        m_Board = boardManager;
        MoveTo(cell);
    }
    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_AudioSource = GetComponent<AudioSource>();

    }
    public void MoveTo(Vector2Int cell)
    {
        //technically the player is not there yet, but the movement is only cosmetic
        //and we know nothing can stop it as we checked everything before starting it
        //so safe to update there!
        m_CellPosition = cell;

        if (immediate)
        {
            m_IsMoving = false;
            transform.position = m_Board.CellToWorld(m_CellPosition);
        }
        else
        {
            m_IsMoving = true;
            m_MoveTarget = m_Board.CellToWorld(m_CellPosition);
        }
        m_Animator.SetBool("Moving", m_IsMoving);
        if (m_IsMoving)
        {
            PlaySound(FootstepSounds);
        }

    }
    public void GameOver()
    {
        m_IsMoving = false;
        m_IsGameOver = true; // Đặt giá trị đúng để chặn di chuyển
        m_Animator.SetTrigger("isLose");
        Debug.Log("game ddax end");

        
    }
    public void Init()
    {
        m_IsMoving = false;

        m_IsGameOver = false;
        m_Animator.ResetTrigger("isLose"); // Reset trigger lose
        m_Animator.Rebind(); // Reset toàn bộ state của Animator
        PlaySound(DownSounds);
    }





    private void Update()
    {
        if (m_IsGameOver)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }
            return;
        }

        if (m_IsMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_MoveTarget, MoveSpeed * Time.deltaTime);

            if (transform.position == m_MoveTarget)
            {
                m_IsMoving = false;
                m_Animator.SetBool("Moving", false);

                var cellData = m_Board.GetCellData(m_CellPosition);
                if (cellData.ContainedObject != null)
                {
                    cellData.ContainedObject.PlayerEntered();
                    PlaySound(EatSounds);
                }
            }
            return;
        }

        if (m_IsGameOver) return;

        Vector2Int newCellTarget = m_CellPosition;
        bool hasMoved = false;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            newCellTarget.y += 1;
            hasMoved = true;
        }
        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            newCellTarget.y -= 1;
            hasMoved = true;
        }
        else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            newCellTarget.x += 1;
            hasMoved = true;
        }
        else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            newCellTarget.x -= 1;
            hasMoved = true;
        }

        if (hasMoved)
        {
            BoardManager.CellData cellData = m_Board.GetCellData(newCellTarget);

            // Nếu ô không tồn tại hoặc không passable (ví dụ tường)
            if (cellData == null || !cellData.Passable)
            {
                Debug.Log("Không thể di chuyển tới ô: " + newCellTarget);
                m_Animator.SetTrigger("ObstacleHit");
                PlaySound(AttackSounds);
                GameManager.Instance.TurnManager.Tick(); // Dành lượt
            }
            else
            {
                GameManager.Instance.TurnManager.Tick(); // Dành lượt trước khi xử lý di chuyển

                // Nếu ô trống, di chuyển
                if (cellData.ContainedObject == null)
                {
                    MoveTo(newCellTarget);
                }
                else
                {
                    // Gọi hàm PlayerWantsToEnter của đối tượng trong ô
                    // Với Food, Soda, Exit, hàm này nên trả về true để cho phép di chuyển
                    // Với Enemy, hàm này trả về false (và bên trong Enemy đã xử lý tấn công)
                    bool canEnter = cellData.ContainedObject.PlayerWantsToEnter();
                    if (canEnter)
                    {
                        MoveTo(newCellTarget);
                    }
                    else
                    {
                        Debug.Log("Không thể đi qua đối tượng tại ô: " + newCellTarget);
                        m_Animator.SetTrigger("ObstacleHit");
                        PlaySound(AttackSounds);
                    }
                }
            }
        }



    }
    private void PlaySound(AudioClip[] clips)
    {
        if (clips.Length > 0)
        {
            m_AudioSource.PlayOneShot(clips[Random.Range(0, clips.Length)]);
        }
    }

}