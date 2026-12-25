using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace QuestApp.Media
{
    [DisallowMultipleComponent]
    public sealed class LocalMediaPlayer : MonoBehaviour
    {
        private AudioSource _audioSource;
        private string[] _tracks = Array.Empty<string>();
        private int _selectedIndex = -1;
        private string _loadedTrackPath;
        private Coroutine _loadRoutine;
        private bool _paused;
        private bool _trackEndHandled;
        private string _status = "Nenhum áudio importado.";

        private void Update()
        {
            if (_audioSource == null || _paused || _loadRoutine != null ||
                _audioSource.clip == null || _audioSource.isPlaying || _trackEndHandled)
                return;

            if (_audioSource.time >= _audioSource.clip.length - 0.08f)
            {
                _trackEndHandled = true;
                if (_tracks.Length > 1)
                    PlayNext();
                else
                    Stop();
            }
        }

        public string StatusText
        {
            get
            {
                string track = !string.IsNullOrWhiteSpace(_loadedTrackPath)
                    ? Path.GetFileName(_loadedTrackPath)
                    : (_selectedIndex >= 0 && _selectedIndex < _tracks.Length
                        ? Path.GetFileName(_tracks[_selectedIndex])
                        : "Nenhuma faixa selecionada");

                string playback = _audioSource != null && _audioSource.isPlaying
                    ? "Reproduzindo"
                    : (_paused ? "Pausado" : "Parado");

                return "BIBLIOTECA: " + _tracks.Length + " arquivo(s)" +
                       "\nFAIXA: " + track +
                       "\nESTADO: " + playback +
                       "\nPROGRESSO: " + GetPlaybackPosition() +
                       "\nVOLUME: " + Mathf.RoundToInt((_audioSource != null ? _audioSource.volume : 0f) * 100f) + "%" +
                       "\n\n" + _status;
            }
        }

        private string LibraryPath => Path.Combine(Application.persistentDataPath, "Media");

        public int TrackCount => _tracks.Length;
        public int SelectedTrackIndex => _selectedIndex;

        public string GetTrackName(int index)
        {
            if (index < 0 || index >= _tracks.Length)
                return string.Empty;

            return Path.GetFileNameWithoutExtension(_tracks[index]);
        }

        public void SelectTrack(int index)
        {
            if (index < 0 || index >= _tracks.Length)
            {
                SetMessage("Faixa inválida.");
                return;
            }

            _selectedIndex = index;
            LoadAndPlaySelected();
        }

        public void Initialize(AudioSource source)
        {
            _audioSource = source;
            if (_audioSource != null)
            {
                _audioSource.playOnAwake = false;
                _audioSource.loop = false;
                _audioSource.spatialBlend = 0f;
                _audioSource.volume = 0.8f;
            }

            RefreshLibrary();
        }

        public void RefreshLibrary()
        {
            try
            {
                Directory.CreateDirectory(LibraryPath);
                string previous = _selectedIndex >= 0 && _selectedIndex < _tracks.Length
                    ? _tracks[_selectedIndex]
                    : null;

                string[] allFiles = Directory.GetFiles(LibraryPath);
                var supported = new System.Collections.Generic.List<string>();

                for (int i = 0; i < allFiles.Length; i++)
                {
                    if (IsSupported(allFiles[i]))
                        supported.Add(allFiles[i]);
                }

                supported.Sort(StringComparer.OrdinalIgnoreCase);
                _tracks = supported.ToArray();
                _selectedIndex = previous == null ? (_tracks.Length > 0 ? 0 : -1) : Array.IndexOf(_tracks, previous);

                if (_selectedIndex < 0 && _tracks.Length > 0)
                    _selectedIndex = 0;

                _status = _tracks.Length == 0
                    ? "Importe arquivos MP3, WAV ou OGG para começar."
                    : "Biblioteca local pronta.";
            }
            catch (Exception exception)
            {
                _tracks = Array.Empty<string>();
                _selectedIndex = -1;
                _status = "Não foi possível ler a biblioteca: " + exception.Message;
                Debug.LogWarning(_status);
            }
        }

        public bool AddImportedFile(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                SetMessage("O arquivo selecionado não foi encontrado.");
                return false;
            }

            if (!IsSupported(path))
            {
                SetMessage("Formato não suportado. Use MP3, WAV ou OGG.");
                return false;
            }

            RefreshLibrary();
            _selectedIndex = Array.IndexOf(_tracks, path);

            if (_selectedIndex < 0)
            {
                SetMessage("O arquivo foi copiado, mas não entrou na biblioteca.");
                return false;
            }

            SetMessage("Importado: " + Path.GetFileName(path));
            return true;
        }

        public void PlayPause()
        {
            if (_audioSource == null)
            {
                SetMessage("O mecanismo de áudio não está disponível.");
                return;
            }

            if (_audioSource.isPlaying)
            {
                _audioSource.Pause();
                _paused = true;
                SetMessage("Reprodução pausada.");
                return;
            }

            if (_paused && _audioSource.clip != null)
            {
                _audioSource.UnPause();
                _paused = false;
                _trackEndHandled = false;
                SetMessage("Reprodução retomada.");
                return;
            }

            if (_audioSource.clip != null && _selectedIndex >= 0)
            {
                _audioSource.Play();
                _trackEndHandled = false;
                SetMessage("Reprodução iniciada.");
                return;
            }

            PlaySelected();
        }

        public void PlayPrevious()
        {
            if (_audioSource != null && _audioSource.clip != null && _audioSource.time > 3f)
            {
                _audioSource.time = 0f;
                if (!_audioSource.isPlaying)
                    _audioSource.Play();
                SetMessage("Faixa reiniciada.");
                return;
            }

            if (_tracks.Length == 0)
            {
                SetMessage("Importe um arquivo de áudio primeiro.");
                return;
            }

            _selectedIndex = _selectedIndex <= 0 ? _tracks.Length - 1 : _selectedIndex - 1;
            LoadAndPlaySelected();
        }

        public void AdjustVolume(float delta)
        {
            if (_audioSource == null)
                return;

            _audioSource.volume = Mathf.Clamp01(_audioSource.volume + delta);
            SetMessage("Volume ajustado.");
        }

        public void SeekRelative(float seconds)
        {
            if (_audioSource == null || _audioSource.clip == null || _loadRoutine != null)
            {
                SetMessage("Carregue uma faixa antes de alterar a posição.");
                return;
            }

            if (float.IsNaN(seconds) || float.IsInfinity(seconds))
                return;

            bool wasPlaying = _audioSource.isPlaying;
            float lastSeekableTime = Mathf.Max(0f, _audioSource.clip.length - 0.05f);
            float targetTime = Mathf.Clamp(_audioSource.time + seconds, 0f, lastSeekableTime);
            _audioSource.time = targetTime;
            _trackEndHandled = !wasPlaying;
            SetMessage("Posição ajustada: " + FormatTime(targetTime));
        }

        public void PlayNext()
        {
            if (_tracks.Length == 0)
            {
                SetMessage("Importe um arquivo de áudio primeiro.");
                return;
            }

            _selectedIndex = (_selectedIndex + 1) % _tracks.Length;
            LoadAndPlaySelected();
        }

        public void Stop()
        {
            if (_loadRoutine != null)
            {
                StopCoroutine(_loadRoutine);
                _loadRoutine = null;
            }

            if (_audioSource != null)
                _audioSource.Stop();

            _paused = false;
            _trackEndHandled = true;
            SetMessage("Reprodução parada.");
        }

        public void SetMessage(string message)
        {
            _status = message ?? string.Empty;
        }

        private void PlaySelected()
        {
            if (_tracks.Length == 0)
            {
                SetMessage("Importe arquivos MP3, WAV ou OGG primeiro.");
                return;
            }

            if (_selectedIndex < 0 || _selectedIndex >= _tracks.Length)
                _selectedIndex = 0;

            LoadAndPlaySelected();
        }

        private void LoadAndPlaySelected()
        {
            if (_loadRoutine != null)
                StopCoroutine(_loadRoutine);

            _trackEndHandled = true;
            _loadRoutine = StartCoroutine(LoadAndPlay(_tracks[_selectedIndex]));
        }

        private IEnumerator LoadAndPlay(string path)
        {
            _paused = false;
            SetMessage("Carregando " + Path.GetFileName(path) + "...");

            AudioType audioType = GetAudioType(path);
            string url;

            try
            {
                url = new Uri(path).AbsoluteUri;
            }
            catch (UriFormatException)
            {
                SetMessage("O caminho do arquivo não é válido.");
                _loadRoutine = null;
                yield break;
            }

            var downloadHandler = new DownloadHandlerAudioClip(url, audioType)
            {
                compressed = true
            };

            using (UnityWebRequest request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbGET, downloadHandler, null))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
                    SetMessage("Falha ao abrir o áudio: " + request.error);
                    _loadRoutine = null;
                    yield break;
                }

                AudioClip clip = DownloadHandlerAudioClip.GetContent(request);
                if (clip == null)
                {
                    SetMessage("O arquivo não pôde ser decodificado.");
                    _loadRoutine = null;
                    yield break;
                }

                if (_audioSource.clip != null)
                    Destroy(_audioSource.clip);

                _audioSource.clip = clip;
                _loadedTrackPath = path;
                _audioSource.Play();
                _trackEndHandled = false;
                SetMessage("Reproduzindo: " + Path.GetFileName(path));
            }

            _loadRoutine = null;
        }

        private string GetPlaybackPosition()
        {
            if (_audioSource == null || _audioSource.clip == null)
                return "--:-- / --:--";

            return FormatTime(_audioSource.time) + " / " + FormatTime(_audioSource.clip.length);
        }

        private static string FormatTime(float seconds)
        {
            int totalSeconds = Mathf.Max(0, Mathf.FloorToInt(seconds));
            return (totalSeconds / 60).ToString("00") + ":" + (totalSeconds % 60).ToString("00");
        }

        private static bool IsSupported(string path)
        {
            string extension = Path.GetExtension(path).ToLowerInvariant();
            return extension == ".mp3" || extension == ".wav" || extension == ".ogg";
        }

        private static AudioType GetAudioType(string path)
        {
            switch (Path.GetExtension(path).ToLowerInvariant())
            {
                case ".wav": return AudioType.WAV;
                case ".ogg": return AudioType.OGGVORBIS;
                default: return AudioType.MPEG;
            }
        }

        private void OnDestroy()
        {
            if (_loadRoutine != null)
                StopCoroutine(_loadRoutine);

            if (_audioSource != null && _audioSource.clip != null)
                Destroy(_audioSource.clip);
        }
    }
}
