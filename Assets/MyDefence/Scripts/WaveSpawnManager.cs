using UnityEngine;

namespace MyDefence
{
    /// <summary>
    /// 적 스폰 및 웨이브를 관리하는 클래스
    /// </summary>
    public class WaveSpawnManager : MonoBehaviour
    {
        #region Variables
        public GameObject enemyPrefab;

        //public Transform start; == this.transform
        #endregion

        #region Unity Event Method
        private void Start()
        {
            //시작점 위치에 enemy 1개 생성
            Instantiate(enemyPrefab, this.transform.position, Quaternion.identity);
        }

        #endregion
    }
}