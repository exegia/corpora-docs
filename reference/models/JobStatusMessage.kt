@Serializable
data class JobStatusMessage(
    val `id`: String,
    val `source_format`: String,
    val `name`: String,
    val `display_name`: String?,
    val `status`: JobStatus,
    val `created_at`: Long,
    val `started_at`: Long?,
    val `finished_at`: Long?,
    val `error`: String?,
    val `logs`: List<String>,
    val `last_log`: String?,
    val `result_filename`: String,
    val `download_ready`: Boolean,
)
