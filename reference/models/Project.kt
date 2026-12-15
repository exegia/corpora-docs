@Serializable
data class Project(
    val `id`: String,
    val `name`: String,
    val `description`: String?,
    val `status`: ProjectStatus,
    val `type`: DocumentType?,
    val `language`: List<LanguageType>?,
    val `category`: CategoryType?,
    val `creator_id`: String,
    val `organization_id`: String?,
    val `created_at`: String,
    val `updated_at`: String,
)
