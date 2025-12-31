using UnityEngine;
using UnityEngine.AI; // Cần thiết cho NavMesh

namespace ithappy.Animals_FREE
{
    [RequireComponent(typeof(CreatureMover))]
    [RequireComponent(typeof(NavMeshAgent))]
    public class AI_Animals : MonoBehaviour
    {
        [Header("AI Settings")]
        public float wanderRadius = 3000f; // Bán kính đi lang thang
        public Vector2 moveTimeRange = new Vector2(3f, 6f);
        public Vector2 idleTimeRange = new Vector2(2f, 5f);
        
        private CreatureMover m_Mover;
        private NavMeshAgent agent;

        [Header("Genetics (Gen Di Truyền)")]
        public float speed = 5f;          
        public float senseRadius = 10f; 
        public float size = 1f;

        [Header("Status")]
        public float energy = 100f;
        public float maxEnergy = 100f;
        public float energyDecay = 5f; // Tốc độ đói

        [Header("Reproduction")]
        public float reproductionThreshold = 150f;
        public GameObject childPrefab;

        // Variables logic
        private Transform targetFood;
        private Vector2 m_VirtualInput;
        private Vector3 m_TargetLookPosition;
        private float stateTimer;
        private bool isMoving;
        private bool isChasingFood; // Trạng thái đang đuổi theo đồ ăn

        void Awake()
        {
            m_Mover = GetComponent<CreatureMover>();
            agent = GetComponent<NavMeshAgent>();
        }

        void Start()
        {
            transform.localScale = Vector3.one * size;
            
            // 2. Chỉnh tốc độ cho NavMesh (để tính toán)
            agent.speed = speed;
            
            // 3. Chỉnh tốc độ đói: Càng to + càng nhanh = Càng nhanh đói
            energyDecay = size * 2f + speed * 0.5f;

            // Quan trọng: Tắt quyền di chuyển của NavMesh để CreatureMover tự lái
            agent.updatePosition = false; 
            agent.updateRotation = false;

            // Bắt đầu hành vi
            PickNewState();
        }

        void Update()
        {
            // 1. Giảm năng lượng
            energy -= energyDecay * Time.deltaTime;
            if (energy <= 0)
            {
                // Die();
                return;
            }

            // 2. Sinh sản nếu đủ năng lượng
            if (energy >= reproductionThreshold)
            {
                Reproduce();
            }

         
            HandleBehavior();

            agent.nextPosition = transform.position;

            SetInputToMover();
        }

        void HandleBehavior()
        {
            // ƯU TIÊN 1: TÌM THỨC ĂN
            // FindFood();

            if (targetFood != null)
            {
                // Nếu thấy đồ ăn -> Chuyển sang chế độ săn mồi
                isChasingFood = true;
                isMoving = true;
                m_TargetLookPosition = targetFood.position;
                
                
            }
            else
            {
                // ƯU TIÊN 2: KHÔNG CÓ ĐỒ ĂN -> ĐI LANG THANG
                isChasingFood = false;
                
                // Đếm ngược thời gian đổi trạng thái (Đi <-> Đứng)
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0)
                {
                    PickNewState();
                }
            }

            // XỬ LÝ DI CHUYỂN DỰA TRÊN TRẠNG THÁI
            if (isMoving)
            {
                // Đi thẳng về hướng Target (Food hoặc điểm Random)
                m_VirtualInput = new Vector2(0, 1); 

                // Nếu đang đi lang thang mà đến đích rồi -> Dừng sớm
                if (!isChasingFood && Vector3.Distance(transform.position, m_TargetLookPosition) < 1f)
                {
                    stateTimer = 0; // Hết giờ đi, chuyển sang đứng
                }
            }
            else
            {
                // Đứng yên
                m_VirtualInput = Vector2.zero;
            }
        }

        // void FindFood()
        // {
        //     // Quét xung quanh
        //     Collider[] hits = Physics.OverlapSphere(transform.position, senseRadius);
        //     float closestDist = Mathf.Infinity;
        //     Transform bestTarget = null;

        //     foreach (var hit in hits)
        //     {
        //         if (hit.CompareTag("Food"))
        //         {
        //             float dist = Vector3.Distance(transform.position, hit.transform.position);
        //             if (dist < closestDist)
        //             {
        //                 closestDist = dist;
        //                 bestTarget = hit.transform;
        //             }
        //         }
        //     }
        //     targetFood = bestTarget;
        // }

        void PickNewState()
        {
            // Đảo trạng thái: Đang đi -> Đứng, Đang đứng -> Đi
            isMoving = !isMoving;

            if (isMoving)
            {
                // -- BẮT ĐẦU ĐI --
                stateTimer = Random.Range(moveTimeRange.x, moveTimeRange.y);

                // Tìm điểm ngẫu nhiên trên NavMesh
                Vector3 randomDirection = Random.insideUnitSphere * wanderRadius;
                randomDirection += transform.position;
                
                NavMeshHit hit;
                // Kiểm tra xem điểm đó có đi được không
                if (NavMesh.SamplePosition(randomDirection, out hit, wanderRadius, 1))
                {
                    m_TargetLookPosition = hit.position;
                }
                else
                {
                    // Nếu không tìm được điểm trên navmesh thì đứng yên
                    isMoving = false; 
                }
            }
            else
            {
                // -- BẮT ĐẦU ĐỨNG NGHỈ --
                stateTimer = Random.Range(idleTimeRange.x, idleTimeRange.y);
                m_VirtualInput = Vector2.zero;
            }
        }

        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Food"))
            {
                energy += 40f; 
                
                // Mẹo: Giới hạn Max Energy để nó không tích năng lượng vô hạn
                if (energy > maxEnergy) energy = maxEnergy;

                // Tái tạo thức ăn ở chỗ khác (Giả lập hệ sinh thái)
                Vector3 randomPos = transform.position + Random.insideUnitSphere * 30f;
                NavMeshHit hit;
                if (NavMesh.SamplePosition(randomPos, out hit, 40f, 1))
                {
                    other.transform.position = hit.position;
                }
                
                targetFood = null; // Ăn xong thì quên mục tiêu
            }
        }

        void Reproduce()
        {
            energy -= 60f; // Mất sức khi đẻ

            GameObject child = Instantiate(childPrefab != null ? childPrefab : this.gameObject, transform.position, Quaternion.identity);
            AI_Animals childBrain = child.GetComponent<AI_Animals>();

      
            childBrain.speed = this.speed * Random.Range(0.9f, 1.1f);
            childBrain.senseRadius = this.senseRadius * Random.Range(0.9f, 1.1f);
            childBrain.size = this.size * Random.Range(0.95f, 1.05f);

            // Reset trạng thái con
            childBrain.energy = 50f; 
            childBrain.targetFood = null;
        }

        // void Die()
        // {
            
        //     Destroy(gameObject);
        // }

        private void SetInputToMover()
        {
            if (m_Mover != null)
            {
                // Gửi input ảo vào bộ di chuyển vật lý
                m_Mover.SetInput(in m_VirtualInput, in m_TargetLookPosition, false, false);
            }
        }

        private void OnDrawGizmosSelected()
        {
            // Vẽ tầm nhìn (Màu vàng)
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, senseRadius);

            // Vẽ đường đi (Màu đỏ)
            if (isMoving || targetFood != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(transform.position, m_TargetLookPosition);
                Gizmos.DrawSphere(m_TargetLookPosition, 0.5f);
            }
        }
    }
}