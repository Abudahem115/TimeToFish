using System.Collections;
using UnityEngine;

namespace GolemKin.Fishing
{
    public class FishingRodBob : MonoBehaviour
    {
        [Header("Bobbing Settings")]
        [SerializeField] private float bobDistance = 0.2f;
        [SerializeField] private float bobRotationAngle = 15f;
        [SerializeField] private float bobDuration = 0.1f;
        [SerializeField] private float bigBobDistance = 0.5f;
        [SerializeField] private float bigBobRotationAngle = 30f;
        [SerializeField] private float bigBobDuration = 0.15f;

        [Header("Casting Settings")]
        [SerializeField] private float castBackAngle = -45f;
        [SerializeField] private float castForwardAngle = 20f;
        [SerializeField] private float castDuration = 0.3f;

        [Header("Shake Settings")]
        [SerializeField] private float shakeIntensity = 0.1f;    // Magnitude of shake
        [SerializeField] private float shakeFrequency = 0.05f;   // Frequency of shake updates
        private bool isShaking = false;

        private Vector3 initialPosition;
        private Quaternion initialRotation;

        private void Start()
        {
            initialPosition = transform.localPosition;
            initialRotation = transform.localRotation;
        }

        public void Bob() { StopAllCoroutines(); StartCoroutine(BobAnimation(bobDistance, bobRotationAngle, bobDuration)); }
        public void BigBob() { StopAllCoroutines(); StartCoroutine(BobAnimation(bigBobDistance, bigBobRotationAngle, bigBobDuration)); }
        public void Cast() { StopAllCoroutines(); StartCoroutine(CastAnimation()); }
        
        public void LineBreak() { StopAllCoroutines(); StartCoroutine(LineBreakAnimation());}

        // Start shaking the rod (for when a fish is hooked)
        public void StartShake()
        {
            if (!isShaking)
            {
                isShaking = true;
                StartCoroutine(ShakeAnimation());
            }
        }

        // Stop shaking the rod
        public void StopShake()
        {
            isShaking = false;
            StopCoroutine(ShakeAnimation());
            transform.localPosition = initialPosition;
            transform.localRotation = initialRotation;
        }

        private IEnumerator ShakeAnimation()
        {
            while (isShaking)
            {
                // Generate random shake values
                Vector3 randomPosition = initialPosition + (Vector3)Random.insideUnitCircle * shakeIntensity;
                Quaternion randomRotation = initialRotation * Quaternion.Euler(
                    Random.Range(-shakeIntensity, shakeIntensity) * 5,
                    Random.Range(-shakeIntensity, shakeIntensity) * 5,
                    Random.Range(-shakeIntensity, shakeIntensity) * 5);

                // Apply shake
                transform.localPosition = randomPosition;
                transform.localRotation = randomRotation;

                yield return new WaitForSeconds(shakeFrequency);
            }

            // Reset to initial position and rotation after shaking
            transform.localPosition = initialPosition;
            transform.localRotation = initialRotation;
        }

        private IEnumerator BobAnimation(float distance, float angle, float duration)
        {
            Vector3 targetPosition = initialPosition + Vector3.down * distance;
            Quaternion targetRotation = initialRotation * Quaternion.Euler(angle, 0f, 0f);

            float time = 0f;
            while (time < duration)
            {
                float t = time / duration;
                transform.localPosition = Vector3.Lerp(initialPosition, targetPosition, t);
                transform.localRotation = Quaternion.Slerp(initialRotation, targetRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            time = 0f;
            while (time < duration)
            {
                float t = time / duration;
                transform.localPosition = Vector3.Lerp(targetPosition, initialPosition, t);
                transform.localRotation = Quaternion.Slerp(targetRotation, initialRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = initialPosition;
            transform.localRotation = initialRotation;
        }
        
        private IEnumerator LineBreakAnimation()
        {
            Quaternion backRotation = initialRotation * Quaternion.Euler(castBackAngle*-1, 0f, 0f);
            Quaternion forwardRotation = initialRotation * Quaternion.Euler(castForwardAngle*-1, 0f, 0f);

            float time = 0f;
            while (time < castDuration)
            {
                float t = time / castDuration;
                transform.localRotation = Quaternion.Slerp(initialRotation, backRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            time = 0f;
            while (time < castDuration)
            {
                float t = time / castDuration;
                transform.localRotation = Quaternion.Slerp(backRotation, forwardRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            time = 0f;
            while (time < castDuration)
            {
                float t = time / castDuration;
                transform.localRotation = Quaternion.Slerp(forwardRotation, initialRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            transform.localRotation = initialRotation;
        }

        private IEnumerator CastAnimation()
        {
            Quaternion backRotation = initialRotation * Quaternion.Euler(castBackAngle, 0f, 0f);
            Quaternion forwardRotation = initialRotation * Quaternion.Euler(castForwardAngle, 0f, 0f);

            float time = 0f;
            while (time < castDuration)
            {
                float t = time / castDuration;
                transform.localRotation = Quaternion.Slerp(initialRotation, backRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            time = 0f;
            while (time < castDuration)
            {
                float t = time / castDuration;
                transform.localRotation = Quaternion.Slerp(backRotation, forwardRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            time = 0f;
            while (time < castDuration)
            {
                float t = time / castDuration;
                transform.localRotation = Quaternion.Slerp(forwardRotation, initialRotation, t);
                time += Time.deltaTime;
                yield return null;
            }

            transform.localRotation = initialRotation;
        }
    }
}
