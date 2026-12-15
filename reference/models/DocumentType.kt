@Serializable
enum class DocumentType {
    @SerialName("book") Book,
    @SerialName("scripture") Scripture,
    @SerialName("document") Document,
    @SerialName("letter") Letter
}
