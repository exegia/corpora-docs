@Serializable
data class CorpusVersion(
    val `id`: String,
    val `label`: String,
    val `title`: String,
    val `at`: String,
    val `current`: Boolean,
    val `snapshot_key`: String?,
    val `files`: List<CorpusVersionFile>?,
    val `notes`: List<String>?,
)
