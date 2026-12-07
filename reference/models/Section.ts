/** Structural node containing ordered children. */
export interface Section {
  /** Identity within the document. */
  id: number
  /** Namespaced semantic role, such as bible:chapter or paper:section. */
  kind: string
  /** Optional display title. */
  title: string | null
  /** Ordered nested sections and blocks. */
  children: Node[]
  /** Descriptive properties. */
  metadata: Metadata
}
