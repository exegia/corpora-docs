@Serializable
enum class SourceFormat {
    @SerialName("epub") Epub,
    @SerialName("html") Html,
    @SerialName("tei") Tei,
    @SerialName("pdf") Pdf,
    @SerialName("plain") Plain,
    @SerialName("tf_zip") TfZip,
    @SerialName("tei_zip") TeiZip
}
