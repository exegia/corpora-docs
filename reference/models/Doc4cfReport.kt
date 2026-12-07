@Serializable
data class Doc4cfReport(
    val `cache_key`: String,
    val `source_digest`: String,
    val `operation`: String,
    val `archive_base64`: String,
    val `validation_passed`: Boolean?,
)
