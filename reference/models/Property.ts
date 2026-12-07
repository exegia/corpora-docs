/** Ordered, repeatable descriptive property. */
export interface Property {
  /** Namespaced property key. */
  key: string
  /** Textual descriptive value; structured analysis belongs in typed annotations. */
  value: string
}
