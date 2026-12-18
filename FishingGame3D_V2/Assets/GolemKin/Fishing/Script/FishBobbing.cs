using UnityEngine;

namespace GolemKin.Fishing
{
    public class FishBobbing : MonoBehaviour
    {
        #region Fields

        [Header("Bobbing Settings")]
        [SerializeField] private GameObject fishAnimMesh;
        [SerializeField] private GameObject bobParent;
        [SerializeField] private GameObject bobbingMesh;
        [SerializeField] private float bobHeight = 0.2f;
        [SerializeField] private float bobSpeed = 1f;
        [SerializeField] private float rotationAmount = 5f;

        [Header("Biting Settings")]
        [SerializeField] private float biteHeight = 0.3f;
        [SerializeField] private float biteSpeed = 1.5f;
        [SerializeField] private float biteRotationAmount = 10f;

        [Header("Catching Settings")]
        [SerializeField] private float swimCircleRadius = 0.5f;  // Radius of the circular path for "swimming"
        [SerializeField] private float swimSpeed = 2f;           // Speed of circular "swimming"
        [SerializeField] private float sporadicRotationAmount = 20f;

        [Header("Transition Settings")]
        [SerializeField] private float transitionSpeed = 2f;

        private Vector3 initialPosition;
        private Quaternion initialRotation;

        private float targetHeight;
        private float targetSpeed;
        private float targetRotationAmount;

        private float currentHeight;
        private float currentSpeed;
        private float currentRotationAmount;
        private float swimAngle = 0f;

        public enum FishState { Inactive, Bobbing, Biting, Swimming }
        private FishState currentState = FishState.Inactive;

        #endregion

        #region Unity Methods

        private void Start()
        {
            initialPosition = bobParent.transform.position;
            initialRotation = bobParent.transform.rotation;
            bobbingMesh.SetActive(false);
            fishAnimMesh.SetActive(false);
            
            currentHeight = bobHeight;
            currentSpeed = bobSpeed;
            currentRotationAmount = rotationAmount;
            SetTargetValues(FishState.Inactive);
        }

        private GameObject fishOld;
        public void Jump(GameObject prefab)
        {
            if(fishOld != null) Destroy(fishOld);
            
            fishAnimMesh.SetActive(true);
            fishOld = Instantiate(prefab, transform.position, Quaternion.Euler(0,90,0), fishAnimMesh.transform);
            fishOld.SetActive(true);
        }
        
        public void ResetState()
        {
            bobbingMesh.SetActive(false);
            fishAnimMesh.SetActive(false);

            bobParent.transform.position = initialPosition;
            bobParent.transform.rotation = initialRotation;
            currentHeight = bobHeight;
            currentSpeed = bobSpeed;
            currentRotationAmount = rotationAmount;
        }

        private void Update()
        {
            if (currentState == FishState.Inactive) return;

            // Smoothly transition to target values
            currentHeight = Mathf.Lerp(currentHeight, targetHeight, Time.deltaTime * transitionSpeed);
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, Time.deltaTime * transitionSpeed);
            currentRotationAmount = Mathf.Lerp(currentRotationAmount, targetRotationAmount, Time.deltaTime * transitionSpeed);

            switch (currentState)
            {
                case FishState.Bobbing:
                case FishState.Biting:
                    Bob();
                    break;
                case FishState.Swimming:
                    SwimInCircle();
                    break;
            }
        }

        #endregion

        #region State Control Methods

        public void SetState(FishState state)
        {
            if (currentState == state) return;

            currentState = state;
            swimAngle = 0f;  // Reset angle for consistent circular movement start

            if (state == FishState.Inactive)
            {
                bobbingMesh.SetActive(false);
            }
            else
            {
                bobbingMesh.SetActive(true);
                SetTargetValues(state);
            }
        }

        private void SetTargetValues(FishState state)
        {
            switch (state)
            {
                case FishState.Bobbing:
                    targetHeight = bobHeight;
                    targetSpeed = bobSpeed;
                    targetRotationAmount = rotationAmount;
                    break;
                case FishState.Biting:
                    targetHeight = biteHeight;
                    targetSpeed = biteSpeed;
                    targetRotationAmount = biteRotationAmount;
                    break;
                case FishState.Swimming:
                    targetHeight = 0f;
                    targetSpeed = swimSpeed;
                    targetRotationAmount = sporadicRotationAmount;
                    break;
            }
        }

        #endregion

        #region Movement Methods

        private void Bob()
        {
            float yOffset = Mathf.Sin(Time.time * currentSpeed) * currentHeight;
            float tilt = Mathf.Sin(Time.time * currentSpeed) * currentRotationAmount;

            bobParent.transform.position = initialPosition + new Vector3(0, yOffset, 0);
            bobParent.transform.rotation = initialRotation * Quaternion.Euler(0, 0, tilt);
        }

        private void SwimInCircle()
        {
            swimAngle += Time.deltaTime * currentSpeed;
            float offsetX = Mathf.Cos(swimAngle) * swimCircleRadius;
            float offsetZ = Mathf.Sin(swimAngle) * swimCircleRadius;
            float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;

            bobParent.transform.position = initialPosition + new Vector3(offsetX, yOffset, offsetZ);
            bobParent.transform.rotation = initialRotation * Quaternion.Euler(0, swimAngle * Mathf.Rad2Deg, 0);
        }

        #endregion
    }
}
