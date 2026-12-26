RID ?= linux-x64
BUILD_DIR = ../build/runtimes/$(RID)/native

UNAME_S := $(shell uname -s)
ifeq ($(UNAME_S),Darwin)
    make_lib = $(addsuffix .dylib,$1)
else
    make_lib = $(addsuffix .so,$1)
endif

LANGUAGES = c cpp c-sharp java javascript python rust typescript tsx

PROJECTS = tree-sitter $(patsubst %,tree-sitter-%,$(LANGUAGES))
LIBRARIES = $(patsubst %,$(BUILD_DIR)/$(call make_lib,lib%),$(PROJECTS))

all: $(BUILD_DIR) $(LIBRARIES)

$(BUILD_DIR):
	mkdir -p $@

$(BUILD_DIR)/$(call make_lib,libtree-sitter-typescript):
	make -C tree-sitter-typescript
	cp tree-sitter-typescript/typescript/$(call make_lib,libtree-sitter-typescript) $@

$(BUILD_DIR)/$(call make_lib,libtree-sitter-tsx):
	make -C tree-sitter-typescript
	cp tree-sitter-typescript/tsx/$(call make_lib,libtree-sitter-tsx) $@

$(BUILD_DIR)/$(call make_lib,lib%):
	make -C $*
	cp $*/$(call make_lib,lib$*) $@

.PHONY: all
