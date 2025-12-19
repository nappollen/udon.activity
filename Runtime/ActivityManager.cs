using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.SDK3.Persistence;

namespace Nappollen.Udon.Activity {
	public class ActivityManager : UdonSharpBehaviour {
		[Tooltip("Intervalle de sauvegarde en secondes")]
		[SerializeField]
		private float saveInterval = 60f;

		private const string PlaytimeKey = "PlayTime";

		private float _currentPlayTime = 0f;
		private float _lastSaveTime    = 0f;
		private bool  _isDataLoaded    = false;

		public override void OnPlayerRestored(VRCPlayerApi player) {
			// On ne charge les données que pour le joueur local
			if (!Utilities.IsValid(player) || !player.isLocal) 
				return;

			if (PlayerData.HasKey(player, PlaytimeKey)) {
				_currentPlayTime = PlayerData.GetFloat(player, PlaytimeKey);
			} else _currentPlayTime = 0f;

			_isDataLoaded = true;
			_lastSaveTime = Time.time;
		}

		private void Update() {
			// Ne rien faire tant que les données ne sont pas chargées
			if (!_isDataLoaded) 
				return;

			_currentPlayTime += Time.deltaTime;

			// Sauvegarde périodique
			if (Time.time - _lastSaveTime >= saveInterval)
				SavePlayTime();
		}

		private void SavePlayTime() {
			if (!_isDataLoaded) 
				return;

			PlayerData.SetFloat(PlaytimeKey, _currentPlayTime);
			_lastSaveTime = Time.time;
		}


		public override void OnPlayerLeft(VRCPlayerApi player) {
			if (!Utilities.IsValid(player) || !player.isLocal) 
				return;
			SavePlayTime();
		}

		private void OnDisable() {
			SavePlayTime();
		}
		
		public float GetCurrentPlayTime() {
			return _currentPlayTime;
		}
	}
}