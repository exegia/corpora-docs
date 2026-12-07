@Serializable
enum class VersionFileKind {
    @SerialName("added") Added,
    @SerialName("modified") Modified,
    @SerialName("deleted") Deleted
}
