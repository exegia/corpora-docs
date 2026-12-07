@Serializable
data class ProjectLicense(
    val `project_id`: String,
    val `licence_id`: String,
    val `agreed_at`: String?,
    val `agreed_by_user_id`: String?,
)
