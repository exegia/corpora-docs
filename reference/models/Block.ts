/** Leaf content node carrying canonical text. */
export interface Block {
  /** Identity within the document. */
  id: number
  /** Namespaced semantic role, such as text:paragraph or manuscript:line. */
  kind: string
  /** Canonical text to which byte offsets apply. */
  text: string
  /** Descriptive properties. */
  metadata: Metadata
}
