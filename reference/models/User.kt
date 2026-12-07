@Serializable
data class User(
    val `id`: String,
    val `username`: String,
    val `email`: String,
    val `name`: String?,
    val `avatar_url`: String?,
    val `vocation`: String?,
    val `tradition`: String?,
    val `languages`: String?,
    val `affiliation`: String?,
    val `website`: String?,
    val `bio`: String?,
    val `created_at`: String,
    val `updated_at`: String?,
)
