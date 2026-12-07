@Serializable
enum class CorpusType {
    @SerialName("text") Text,
    @SerialName("web") Web,
    @SerialName("parallel") Parallel,
    @SerialName("speech") Speech,
    @SerialName("docs") Docs
}
