## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.Handwritten()
       sub       rsp,18
       xor       eax,eax
       mov       [rsp+10],rax
       mov       [rsp+8],rax
       lea       rdx,[rsp+8]
       lea       rsi,[rsp+10]
       call      qword ptr [7FFA2BDA4810]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rax,[rsp+10]
       mov       eax,[rax+10]
       mov       rcx,[rsp+8]
       mov       ecx,[rcx+10]
       cmp       eax,ecx
       setg      dl
       movzx     edx,dl
       mov       edi,0FFFFFFFF
       mov       eax,edi
       cmovge    eax,edx
       add       rsp,18
       ret
; Total bytes of code 71
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.ComparerCreate()
       push      rbp
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-18],rax
       mov       rbx,rdi
       lea       rdx,[rbp-18]
       lea       rsi,[rbp-10]
       mov       rdi,rbx
       call      qword ptr [7F5C373D4708]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rdi,[rbx+28]
       mov       rsi,offset MT_System.Collections.Generic.ComparisonComparer<ComparisonBenchmarks+Item>
       cmp       [rdi],rsi
       jne       short M00_L02
       mov       rsi,[rbp-10]
       mov       rdx,[rbp-18]
       mov       rbx,[rdi+8]
       mov       rdi,offset ComparisonBenchmarks+<>c.<Setup>b__8_1(Item, Item)
       cmp       [rbx+18],rdi
       jne       short M00_L01
       mov       rdi,[rbx+8]
       call      qword ptr [7F5C36EC7480]; ComparisonBenchmarks+<>c.<Setup>b__8_1(Item, Item)
M00_L00:
       nop
       add       rsp,18
       pop       rbx
       pop       rbp
       ret
M00_L01:
       mov       rdi,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       short M00_L00
M00_L02:
       mov       rdx,[rbp-18]
       mov       rsi,[rbp-10]
       mov       r11,7F5C35470670
       call      qword ptr [r11]
       jmp       short M00_L00
; Total bytes of code 138
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```
```assembly
; ComparisonBenchmarks+<>c.<Setup>b__8_1(Item, Item)
       mov       eax,[rsi+10]
       mov       ecx,[rdx+10]
       cmp       eax,ecx
       setg      dl
       movzx     edx,dl
       mov       edi,0FFFFFFFF
       mov       eax,edi
       cmovge    eax,edx
       ret
; Total bytes of code 25
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.TypedComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rax
       mov       rbx,rdi
       lea       rdx,[rbp-38]
       lea       rsi,[rbp-30]
       mov       rdi,rbx
       call      qword ptr [731CEB1B4810]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rdi,[rbx+18]
       mov       rbx,[rbp-30]
       mov       r15,[rbp-38]
       cmp       [rdi],dil
       cmp       rbx,r15
       je        near ptr M00_L16
       test      rbx,rbx
       je        near ptr M00_L02
       test      r15,r15
       je        near ptr M00_L03
       mov       rax,[rdi+10]
       test      rax,rax
       je        near ptr M00_L12
       mov       rsi,offset Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass26_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
       cmp       [rax+18],rsi
       jne       near ptr M00_L11
       mov       r14,[rax+8]
       mov       r13,[r14+8]
       mov       rax,[r14+10]
       mov       rsi,offset ComparisonBenchmarks+<>c.<Setup>b__8_0(Item)
       cmp       [rax+18],rsi
       jne       short M00_L06
       mov       r12d,[rbx+10]
       mov       edx,[r15+10]
       mov       rsi,offset MT_System.Collections.Generic.GenericComparer<System.Int32>
       cmp       [r13],rsi
       jne       short M00_L07
       cmp       r12d,edx
       setg      r13b
       movzx     r13d,r13b
       mov       esi,0FFFFFFFF
       cmovl     r13d,esi
M00_L00:
       cmp       byte ptr [r14+18],0
       jne       short M00_L08
       mov       eax,r13d
M00_L01:
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L02:
       cmp       byte ptr [rdi+28],0
       jne       short M00_L04
       jmp       short M00_L05
M00_L03:
       cmp       byte ptr [rdi+28],0
       jne       short M00_L05
M00_L04:
       mov       eax,1
       jmp       short M00_L01
M00_L05:
       mov       eax,0FFFFFFFF
       jmp       short M00_L01
M00_L06:
       mov       rsi,rbx
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r12d,eax
       mov       rax,[r14+10]
       mov       rsi,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       edx,eax
M00_L07:
       mov       rdi,r13
       mov       esi,r12d
       mov       r11,731CE9260670
       call      qword ptr [r11]
       mov       r13d,eax
       jmp       short M00_L00
M00_L08:
       mov       rdi,[r14]
       mov       rsi,[rdi+30]
       mov       rsi,[rsi]
       mov       rax,[rsi+18]
       test      rax,rax
       je        short M00_L09
       mov       rdi,rax
       jmp       short M00_L10
M00_L09:
       mov       rsi,731CEB11F148
       call      qword ptr [731CEA12F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdi,rax
M00_L10:
       mov       esi,r13d
       call      qword ptr [731CEB13C090]
       jmp       near ptr M00_L01
M00_L11:
       mov       rsi,rbx
       mov       rdx,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       jmp       near ptr M00_L01
M00_L12:
       mov       r14,[rdi+8]
       test      r14,r14
       jne       short M00_L13
       call      qword ptr [731CEB13C030]
       mov       r14,rax
M00_L13:
       xor       r13d,r13d
       cmp       dword ptr [r14+8],0
       jle       short M00_L16
M00_L14:
       mov       rax,[r14+r13*8+10]
       mov       rsi,rbx
       mov       rdx,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       test      eax,eax
       jne       short M00_L15
       inc       r13d
       cmp       [r14+8],r13d
       jg        short M00_L14
       jmp       short M00_L16
M00_L15:
       jmp       near ptr M00_L01
M00_L16:
       xor       eax,eax
       jmp       near ptr M00_L01
; Total bytes of code 450
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```
```assembly
; Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass26_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       push      rax
       lea       rbp,[rsp+30]
       mov       [rbp-30],rdi
       mov       rbx,rdi
       mov       r15,rdx
       mov       r14,[rbx+8]
       mov       rax,[rbx+10]
       mov       rdi,offset ComparisonBenchmarks+<>c.<Setup>b__8_0(Item)
       cmp       [rax+18],rdi
       jne       short M02_L01
       mov       r13d,[rsi+10]
       mov       edx,[r15+10]
       mov       rsi,offset MT_System.Collections.Generic.GenericComparer<System.Int32>
       cmp       [r14],rsi
       jne       short M02_L02
       cmp       r13d,edx
       setg      r12b
       movzx     r12d,r12b
       mov       esi,0FFFFFFFF
       cmovl     r12d,esi
M02_L00:
       cmp       byte ptr [rbx+18],0
       jne       short M02_L03
       mov       eax,r12d
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L01:
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r13d,eax
       mov       rax,[rbx+10]
       mov       rsi,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       edx,eax
M02_L02:
       mov       rdi,r14
       mov       esi,r13d
       mov       r11,731CE9260668
       call      qword ptr [r11]
       mov       r12d,eax
       jmp       short M02_L00
M02_L03:
       mov       rdi,[rbx]
       mov       rsi,[rdi+30]
       mov       rsi,[rsi]
       mov       rax,[rsi+18]
       test      rax,rax
       je        short M02_L04
       mov       rdi,rax
       jmp       short M02_L05
M02_L04:
       mov       rsi,731CEB11F148
       call      qword ptr [731CEA12F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       rdi,rax
M02_L05:
       mov       esi,r12d
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [731CEB13C090]
; Total bytes of code 233
```
```assembly
; ComparisonBenchmarks+<>c.<Setup>b__8_0(Item)
       mov       eax,[rsi+10]
       ret
; Total bytes of code 4
```
```assembly
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0B0]
       mov       rdx,rsi
       mov       [rbp-8C],rdx
       mov       rsi,rdi
       mov       [rbp-94],rsi
       xor       edi,edi
       mov       [rbp-9C],rdi
       mov       ecx,0FFFFFFFF
       mov       [rbp-84],ecx
       xor       r8d,r8d
       mov       [rbp-0A4],r8
       lea       rdi,[rbp-80]
       call      qword ptr [731CE9D6D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdx,[rbp-8C]
       mov       rsi,[rbp-94]
       mov       rdi,[rbp-9C]
       mov       ecx,[rbp-84]
       mov       r8,[rbp-0A4]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rdi,[rbp-80]
       call      qword ptr [731CE9D6D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       add       rsp,88
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 162
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rbp
       push      r15
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+20]
       mov       [rbp-18],rdi
       mov       rbx,rsi
       call      qword ptr [731CE9D71B58]
       mov       r15,rax
       mov       rdi,rax
       call      qword ptr [731CE9D6D148]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [731CE9D7C0B0]
       mov       rcx,rax
       test      rcx,rcx
       je        short M05_L00
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M05_L00
       mov       rsi,rax
       call      qword ptr [731CE9D6D180]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M05_L00:
       mov       rax,rcx
       add       rsp,10
       pop       rbx
       pop       r15
       pop       rbp
       ret
; Total bytes of code 95
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.LegacyArrayDispatch()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rax
       mov       rbx,rdi
       lea       rdx,[rbp-38]
       lea       rsi,[rbp-30]
       mov       rdi,rbx
       call      qword ptr [77670D7C4708]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rbx,[rbx+30]
       mov       r15,[rbp-30]
       mov       r14,[rbp-38]
       cmp       [rbx],bl
       cmp       r15,r14
       je        near ptr M00_L13
       test      r15,r15
       je        near ptr M00_L02
       test      r14,r14
       je        near ptr M00_L03
       mov       rsi,[rbx+8]
       cmp       dword ptr [rsi+8],1
       jne       near ptr M00_L09
       cmp       dword ptr [rsi+8],0
       jbe       near ptr M00_L14
       mov       rbx,[rsi+10]
       mov       rsi,offset ComparisonBenchmarks+<>c__DisplayClass8_0.<Setup>b__3(Item, Item)
       cmp       [rbx+18],rsi
       jne       near ptr M00_L08
       mov       rbx,[rbx+8]
       mov       r13,[rbx+8]
       mov       rax,[rbx+10]
       mov       rsi,offset ComparisonBenchmarks+<>c.<Setup>b__8_2(Item)
       cmp       [rax+18],rsi
       jne       short M00_L04
       mov       r12d,[r15+10]
       mov       edx,[r14+10]
       mov       rsi,offset MT_System.Collections.Generic.GenericComparer<System.Int32>
       cmp       [r13],rsi
       jne       short M00_L05
       cmp       r12d,edx
       setg      al
       movzx     eax,al
       mov       esi,0FFFFFFFF
       cmovl     eax,esi
M00_L00:
       cmp       byte ptr [rbx+18],0
       jne       short M00_L06
M00_L01:
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L02:
       mov       eax,0FFFFFFFF
       jmp       short M00_L01
M00_L03:
       mov       eax,1
       jmp       short M00_L01
M00_L04:
       mov       rsi,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r12d,eax
       mov       rax,[rbx+10]
       mov       rsi,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       edx,eax
M00_L05:
       mov       rdi,r13
       mov       esi,r12d
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M00_L00
M00_L06:
       cmp       eax,80000000
       je        short M00_L07
       mov       esi,80000000
       mov       edx,eax
       neg       edx
       cmp       eax,7FFFFFFF
       mov       eax,edx
       cmove     eax,esi
       jmp       short M00_L01
M00_L07:
       mov       eax,7FFFFFFF
       jmp       short M00_L01
M00_L08:
       mov       rsi,r15
       mov       rdx,r14
       mov       rdi,[rbx+8]
       call      qword ptr [rbx+18]
       jmp       short M00_L01
M00_L09:
       xor       r13d,r13d
       jmp       short M00_L11
M00_L10:
       mov       rsi,[rbx+8]
       cmp       r13d,[rsi+8]
       jae       short M00_L14
       mov       rax,[rsi+r13*8+10]
       mov       rsi,r15
       mov       rdx,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       test      eax,eax
       jne       short M00_L12
       inc       r13d
M00_L11:
       mov       rsi,[rbx+8]
       cmp       [rsi+8],r13d
       jg        short M00_L10
       jmp       short M00_L13
M00_L12:
       jmp       near ptr M00_L01
M00_L13:
       xor       eax,eax
       jmp       near ptr M00_L01
M00_L14:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 410
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```
```assembly
; ComparisonBenchmarks+<>c__DisplayClass8_0.<Setup>b__3(Item, Item)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rdx
       mov       r14,[rbx+8]
       mov       rax,[rbx+10]
       mov       rdi,offset ComparisonBenchmarks+<>c.<Setup>b__8_2(Item)
       cmp       [rax+18],rdi
       jne       short M02_L01
       mov       r13d,[rsi+10]
       mov       edx,[r15+10]
       mov       rsi,offset MT_System.Collections.Generic.GenericComparer<System.Int32>
       cmp       [r14],rsi
       jne       short M02_L02
       cmp       r13d,edx
       setg      al
       movzx     eax,al
       mov       esi,0FFFFFFFF
       cmovl     eax,esi
M02_L00:
       cmp       byte ptr [rbx+18],0
       jne       short M02_L03
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L01:
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r13d,eax
       mov       rax,[rbx+10]
       mov       rsi,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       edx,eax
M02_L02:
       mov       rdi,r14
       mov       esi,r13d
       mov       rax,[r14]
       mov       rax,[rax+40]
       call      qword ptr [rax+20]
       jmp       short M02_L00
M02_L03:
       mov       ecx,7FFFFFFF
       mov       edx,80000000
       mov       edi,eax
       neg       edi
       cmp       eax,7FFFFFFF
       cmovne    edx,edi
       cmp       eax,80000000
       mov       eax,edx
       cmove     eax,ecx
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 183
```
```assembly
; ComparisonBenchmarks+<>c.<Setup>b__8_2(Item)
       mov       eax,[rsi+10]
       ret
; Total bytes of code 4
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.DynamicComparer()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-28],rax
       mov       [rbp-30],rax
       mov       rbx,rdi
       lea       rdx,[rbp-30]
       lea       rsi,[rbp-28]
       mov       rdi,rbx
       call      qword ptr [7949505A4708]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rdi,[rbx+20]
       mov       rbx,[rbp-28]
       mov       r15,[rbp-30]
       cmp       [rdi],dil
       cmp       rbx,r15
       je        near ptr M00_L09
       test      rbx,rbx
       je        short M00_L01
       test      r15,r15
       je        short M00_L02
       mov       rax,[rdi+10]
       test      rax,rax
       je        short M00_L05
       mov       rsi,rbx
       mov       rdx,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
M00_L00:
       nop
       add       rsp,10
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L01:
       cmp       byte ptr [rdi+28],0
       jne       short M00_L03
       jmp       short M00_L04
M00_L02:
       cmp       byte ptr [rdi+28],0
       jne       short M00_L04
M00_L03:
       mov       eax,1
       jmp       short M00_L00
M00_L04:
       mov       eax,0FFFFFFFF
       jmp       short M00_L00
M00_L05:
       mov       r14,[rdi+8]
       test      r14,r14
       jne       short M00_L06
       call      qword ptr [79495051C030]
       mov       r14,rax
M00_L06:
       xor       r13d,r13d
       cmp       dword ptr [r14+8],0
       jle       short M00_L09
M00_L07:
       mov       rax,[r14+r13*8+10]
       mov       rsi,rbx
       mov       rdx,r15
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       test      eax,eax
       jne       short M00_L08
       inc       r13d
       cmp       [r14+8],r13d
       jg        short M00_L07
       jmp       short M00_L09
M00_L08:
       jmp       short M00_L00
M00_L09:
       xor       eax,eax
       jmp       short M00_L00
; Total bytes of code 212
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.NaiveReflection()
       push      rbp
       push      r15
       push      r14
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-20],rax
       mov       [rbp-28],rax
       lea       rdx,[rbp-28]
       lea       rsi,[rbp-20]
       call      qword ptr [78844BBC4708]; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       mov       rsi,[rbp-20]
       mov       rdi,7864E9000410
       mov       rbx,[rdi]
       mov       rdi,rbx
       cmp       qword ptr [rdi+18],0
       je        short M00_L00
       mov       rdi,[rdi+18]
       jmp       short M00_L01
M00_L00:
       xor       edi,edi
M00_L01:
       test      rdi,rdi
       je        near ptr M00_L07
       mov       edx,3C
       xor       ecx,ecx
       xor       r8d,r8d
       xor       r9d,r9d
       call      qword ptr [78844AF75258]; System.Reflection.RuntimeMethodInfo.Invoke(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
       mov       r15,rax
       mov       r14,offset MT_System.Int32
       cmp       [r15],r14
       je        short M00_L02
       mov       rsi,r15
       mov       rdi,r14
       call      System.Runtime.CompilerServices.CastHelpers.Unbox(System.Runtime.CompilerServices.MethodTable*, System.Object)
M00_L02:
       mov       r15d,[r15+8]
       mov       rsi,[rbp-28]
       cmp       qword ptr [rbx+18],0
       je        short M00_L03
       mov       rdi,[rbx+18]
       jmp       short M00_L04
M00_L03:
       xor       edi,edi
M00_L04:
       test      rdi,rdi
       je        short M00_L08
       mov       edx,3C
       xor       ecx,ecx
       xor       r8d,r8d
       xor       r9d,r9d
       call      qword ptr [78844AF75258]; System.Reflection.RuntimeMethodInfo.Invoke(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
       mov       rbx,rax
       cmp       [rbx],r14
       je        short M00_L05
       mov       rsi,rbx
       mov       rdi,r14
       call      System.Runtime.CompilerServices.CastHelpers.Unbox(System.Runtime.CompilerServices.MethodTable*, System.Object)
M00_L05:
       mov       eax,[rbx+8]
       cmp       r15d,eax
       jge       short M00_L09
       mov       eax,0FFFFFFFF
M00_L06:
       add       rsp,18
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L07:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [78844BBC7F90]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [78844AF0F768]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L08:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [78844BBC7F90]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [78844AF0F768]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L09:
       cmp       r15d,eax
       setg      al
       movzx     eax,al
       jmp       short M00_L06
; Total bytes of code 322
```
```assembly
; ComparisonBenchmarks.GetOperands(Item ByRef, Item ByRef)
       push      r15
       push      r14
       push      r13
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       rdi,rsi
       mov       r15,rdx
       mov       r14d,[rbx+38]
       inc       r14d
       mov       [rbx+38],r14d
       and       r14d,1
       mov       rsi,[rbx+8]
       cmp       r14d,[rsi+8]
       jae       short M01_L00
       mov       r13d,r14d
       mov       rsi,[rsi+r13*8+10]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rdi,[rbx+10]
       cmp       r14d,[rdi+8]
       jae       short M01_L00
       mov       rsi,[rdi+r13*8+10]
       mov       rdi,r15
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       nop
       add       rsp,8
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       ret
M01_L00:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 97
```
```assembly
; System.Reflection.RuntimeMethodInfo.Invoke(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,58
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-60],rax
       mov       [rbp-2C],edx
       mov       rbx,rdi
       mov       r15,rsi
       mov       r13,rcx
       mov       r14,r8
       mov       r12,r9
M02_L00:
       cmp       qword ptr [rbx+48],0
       jne       near ptr M02_L03
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-38],rax
       mov       rcx,[rbx+30]
       test      rcx,rcx
       jne       short M02_L01
       mov       rdi,rbx
       call      qword ptr [78844AF0D278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rcx,rax
M02_L01:
       mov       rcx,[rcx+8]
       mov       [rbp-80],rcx
       mov       [rbp-48],rcx
       mov       rax,[rbp-38]
       lea       rdi,[rax+30]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-38]
       lea       rdi,[rax+28]
       mov       rsi,[rbp-48]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-80]
       mov       ecx,[rcx+8]
       mov       rax,[rbp-38]
       mov       [rax+40],ecx
       lea       rcx,[rax+44]
       lea       rsi,[rax+38]
       lea       rdx,[rax+20]
       mov       rdi,[rbp-48]
       call      qword ptr [78844AF0D2F0]; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[rbx+30]
       test      rsi,rsi
       jne       short M02_L02
       mov       rdi,rbx
       call      qword ptr [78844AF0D278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M02_L02:
       mov       rax,[rbp-38]
       lea       rdi,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      qword ptr [78844AF0D398]; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       rcx,[rbp-38]
       mov       [rcx+3C],eax
       mov       rdi,offset MT_System.Reflection.InvokerEmitUtil+InvokeFunc_RefArgs
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-40],rax
       lea       rdi,[rax+8]
       mov       rsi,[rbp-38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       mov       rax,[rbp-40]
       mov       [rax+18],rdi
       mov       rcx,[rbp-38]
       lea       rdi,[rcx+18]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-38]
       call      CORINFO_HELP_ASSIGN_REF
M02_L03:
       mov       rdi,[rbx+48]
       test      dword ptr [rdi+3C],102
       jne       near ptr M02_L15
       test      byte ptr [rbx+5C],10
       jne       short M02_L07
       test      r15,r15
       je        near ptr M02_L16
       mov       rdi,[rbx+8]
       cmp       byte ptr [rdi+9C],0
       jne       near ptr M02_L17
       mov       rax,[rbx+38]
M02_L04:
       mov       rdi,offset MT_System.RuntimeType
       cmp       [rax],rdi
       jne       near ptr M02_L25
       mov       [rbp-50],rax
       mov       rdi,[rax+18]
       mov       rcx,r15
       mov       rsi,[rcx]
       cmp       rsi,rdi
       jne       near ptr M02_L18
M02_L05:
       test      rcx,rcx
       setne     cl
       movzx     ecx,cl
M02_L06:
       test      ecx,ecx
       je        near ptr M02_L26
M02_L07:
       test      r14,r14
       jne       near ptr M02_L27
       xor       eax,eax
M02_L08:
       mov       rcx,[rbx+30]
       test      rcx,rcx
       jne       short M02_L09
       mov       [rbp-30],eax
       mov       rdi,rbx
       call      qword ptr [78844AF0D278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rcx,rax
       mov       eax,[rbp-30]
M02_L09:
       mov       rdi,[rcx+8]
       cmp       [rdi+8],eax
       jne       near ptr M02_L28
       test      eax,eax
       jne       near ptr M02_L29
       cmp       qword ptr [rbx+48],0
       jne       near ptr M02_L12
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M02_L10
       mov       rdi,rbx
       call      qword ptr [78844AF0D278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M02_L10:
       mov       r14,[rax+8]
       mov       r12,r14
       lea       rdi,[r13+30]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[r13+28]
       mov       rsi,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       ecx,[r14+8]
       mov       [r13+40],ecx
       lea       rcx,[r13+44]
       lea       rsi,[r13+38]
       lea       rdx,[r13+20]
       mov       rdi,r12
       call      qword ptr [78844AF0D2F0]; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[rbx+30]
       test      rsi,rsi
       jne       short M02_L11
       mov       rdi,rbx
       call      qword ptr [78844AF0D278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M02_L11:
       lea       rdi,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      qword ptr [78844AF0D398]; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       [r13+3C],eax
       mov       rdi,offset MT_System.Reflection.InvokerEmitUtil+InvokeFunc_RefArgs
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       lea       rdi,[r14+8]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       mov       [r14+18],rdi
       lea       rdi,[r13+18]
       mov       rsi,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+48]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
M02_L12:
       mov       rbx,[rbx+48]
       test      byte ptr [rbx+38],20
       je        near ptr M02_L31
M02_L13:
       mov       rax,[rbx+18]
       mov       rsi,r15
       xor       edx,edx
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       nop
M02_L14:
       add       rsp,58
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M02_L15:
       mov       rdi,rbx
       call      qword ptr [78844BBC7FA8]
       int       3
M02_L16:
       mov       rdi,offset MT_System.Reflection.TargetException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [78844BBCC018]
       mov       rsi,rax
       mov       rdi,r15
       xor       edx,edx
       call      qword ptr [78844BBCC030]
       mov       rdi,r15
       call      CORINFO_HELP_THROW
       int       3
M02_L17:
       xor       eax,eax
       jmp       near ptr M02_L04
M02_L18:
       mov       rdx,7864E9000038
       mov       rdx,[rdx]
       add       rdx,10
       mov       [rbp-58],rdx
       rorx      r8,rsi,20
       xor       r8,rdi
       mov       r9,9E3779B97F4A7C15
       imul      r8,r9
       mov       r9d,[rdx]
       shrx      r8,r8,r9
       xor       r9d,r9d
       cmp       r9d,8
       jge       short M02_L22
M02_L19:
       lea       r10d,[r8+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rdx+r10*8]
       mov       r11d,[r10]
       and       r11d,0FFFFFFFE
       cmp       [r10+8],rsi
       jne       short M02_L20
       mov       rdx,rdi
       xor       rdx,[r10+10]
       cmp       rdx,1
       jbe       short M02_L21
M02_L20:
       test      r11d,r11d
       je        short M02_L22
       inc       r9d
       add       r8d,r9d
       mov       rdx,[rbp-58]
       and       r8d,[rdx+4]
       cmp       r9d,8
       jl        short M02_L19
       jmp       short M02_L22
M02_L21:
       cmp       r11d,[r10]
       jne       short M02_L22
       jmp       short M02_L23
M02_L22:
       mov       edx,2
M02_L23:
       cmp       edx,1
       je        near ptr M02_L05
       test      edx,edx
       jne       short M02_L24
       xor       ecx,ecx
       jmp       near ptr M02_L05
M02_L24:
       mov       rsi,r15
       call      qword ptr [78844AB2F7F8]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       mov       rcx,rax
       jmp       near ptr M02_L05
M02_L25:
       mov       rdi,rax
       mov       rsi,r15
       mov       rax,[rax]
       mov       rax,[rax+0A0]
       call      qword ptr [rax+8]
       mov       ecx,eax
       jmp       near ptr M02_L06
M02_L26:
       call      qword ptr [78844BBCC048]
       mov       r14,rax
       mov       rdi,offset MT_System.Reflection.TargetException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,rbx
       call      qword ptr [78844AF751A0]; System.Reflection.RuntimeMethodInfo.get_DeclaringType()
       mov       rbx,rax
       mov       rdi,r15
       call      qword ptr [78844AF0D590]; System.Object.GetType()
       mov       rdx,rax
       mov       rsi,rbx
       mov       rdi,r14
       call      qword ptr [78844AF0F750]
       mov       rsi,rax
       mov       rdi,r13
       xor       edx,edx
       call      qword ptr [78844BBCC030]
       mov       rdi,r13
       call      CORINFO_HELP_THROW
       int       3
M02_L27:
       mov       eax,[r14+8]
       mov       [rbp-30],eax
       mov       eax,[rbp-30]
       jmp       near ptr M02_L08
M02_L28:
       call      qword ptr [78844BBC7FC0]
       int       3
M02_L29:
       cmp       eax,4
       ja        short M02_L30
       mov       edi,eax
       lea       rax,[78844ABA7038]
       mov       eax,[rax+rdi*4]
       lea       rcx,[M02_L00]
       add       rax,rcx
       jmp       rax
M02_L30:
       cmp       qword ptr [rbx+48],0
       jne       near ptr M02_L35
       jmp       near ptr M02_L34
M02_L31:
       mov       rdx,[rbx+30]
       lea       rsi,[rbx+18]
       lea       rdi,[rbx+38]
       mov       ecx,1
       call      qword ptr [78844AF0D608]; System.Reflection.MethodInvokerCommon.DetermineStrategy_RefArgs(InvokerStrategy ByRef, InvokeFunc_RefArgs ByRef, System.Reflection.MethodBase, Boolean)
       jmp       near ptr M02_L13
       cmp       qword ptr [rbx+48],0
       jne       short M02_L32
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-68],rax
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [78844AF0D260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-68]
       call      CORINFO_HELP_ASSIGN_REF
M02_L32:
       mov       rdi,[rbx+48]
       mov       rsi,r15
       mov       edx,[rbp-2C]
       mov       rcx,r13
       mov       r8,r14
       mov       r9,r12
       cmp       [rdi],edi
       call      qword ptr [78844BBC7FD8]
       jmp       near ptr M02_L14
       cmp       qword ptr [rbx+48],0
       jne       short M02_L33
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-70],rax
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [78844AF0D260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-70]
       call      CORINFO_HELP_ASSIGN_REF
M02_L33:
       mov       rdi,[rbx+48]
       mov       rsi,r15
       mov       edx,[rbp-2C]
       mov       rcx,r13
       mov       r8,r14
       mov       r9,r12
       cmp       [rdi],edi
       call      qword ptr [78844AF0D470]; System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
       jmp       near ptr M02_L14
M02_L34:
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-78],rax
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [78844AF0D260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-78]
       call      CORINFO_HELP_ASSIGN_REF
M02_L35:
       mov       rdi,[rbx+48]
       mov       rsi,r15
       mov       edx,[rbp-2C]
       mov       rcx,r13
       mov       r8,r14
       mov       r9,r12
       cmp       [rdi],edi
       call      qword ptr [78844BBCC000]
       jmp       near ptr M02_L14
       push      rax
       mov       rsi,rdi
       mov       rdi,offset MT_System.Exception
       call      qword ptr [78844AB26838]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       jne       short M02_L36
       xor       eax,eax
       jmp       short M02_L37
M02_L36:
       mov       [rbp-60],rsi
       test      dword ptr [rbp-2C],2000000
       sete      al
       movzx     eax,al
M02_L37:
       add       rsp,8
       ret
       push      rax
       mov       rdi,offset MT_System.Reflection.TargetInvocationException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       rdi,r15
       mov       rsi,[rbp-60]
       call      qword ptr [78844BBCC060]
       mov       rdi,r15
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 1528
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.Unbox(System.Runtime.CompilerServices.MethodTable*, System.Object)
       cmp       [rsi],rdi
       jne       short M03_L00
       lea       rax,[rsi+8]
       ret
M03_L00:
       jmp       qword ptr [78844BBC7F78]; System.Runtime.CompilerServices.CastHelpers.Unbox_Helper(System.Runtime.CompilerServices.MethodTable*, System.Object)
; Total bytes of code 16
```
```assembly
; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       push      r15
       push      rbx
       push      rax
       mov       rbx,rdi
       call      qword ptr [78844A775A48]
       mov       r15,rax
       mov       rdx,[rbx+38]
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [78844A77CF00]; Precode of System.Signature..ctor(System.IRuntimeMethodInfo, System.RuntimeType)
       lea       rdi,[rbx+30]
       mov       rsi,r15
       call      qword ptr [78844A76D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       rax,r15
       add       rsp,8
       pop       rbx
       pop       r15
       ret
; Total bytes of code 56
```
```assembly
; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       mov       r15,rdi
       mov       r13,rsi
       mov       rbx,rdx
       mov       r14,rcx
       call      qword ptr [78844A76D4E0]
       mov       r12,rax
       lea       rax,[r12+18]
       mov       rsi,rax
       mov       [rbp-40],rsi
       mov       rax,rsi
       cmp       dword ptr [rax],0
       jl        short M05_L01
       cmp       dword ptr [rax],0
       jg        short M05_L00
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,rax
       call      qword ptr [78844A77E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M05_L01
M05_L00:
       lea       rax,[r12+14]
       cmp       dword ptr [rax],0
       jl        short M05_L05
       cmp       dword ptr [rax],0
       jg        short M05_L01
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,rax
       call      qword ptr [78844A77E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M05_L05
M05_L01:
       add       r12,14
       cmp       dword ptr [r12],0
       jl        short M05_L03
       cmp       dword ptr [r12],0
       jg        short M05_L02
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,r12
       call      qword ptr [78844A77E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M05_L03
M05_L02:
       mov       rsi,[rbp-40]
       cmp       dword ptr [rsi],0
       jl        short M05_L04
       cmp       dword ptr [rsi],0
       jg        short M05_L03
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       call      qword ptr [78844A77E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M05_L04
M05_L03:
       xor       edi,edi
       mov       [r13],edi
       jmp       short M05_L06
M05_L04:
       mov       dword ptr [r13],15
       jmp       short M05_L06
M05_L05:
       mov       dword ptr [r13],2A
M05_L06:
       mov       r13d,[r15+8]
       mov       edi,r13d
       call      qword ptr [78844A778E70]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [78844A76D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       byte ptr [r14],0
       xor       r12d,r12d
       cmp       r12d,r13d
       jge       near ptr M05_L14
M05_L07:
       mov       eax,r12d
       mov       [rbp-30],rax
       mov       rcx,[r15+rax*8+10]
       mov       [rbp-38],rcx
       mov       rdi,rcx
       cmp       [rdi],edi
       call      qword ptr [78844A77D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,10
       jne       short M05_L10
       mov       rax,[rbp-38]
       mov       rdi,[rax+18]
       call      qword ptr [78844A77CBA8]
       test      rax,rax
       je        short M05_L08
       mov       rdi,rax
       call      qword ptr [78844A77CB40]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdi,rax
       jmp       short M05_L09
M05_L08:
       xor       edi,edi
M05_L09:
       call      qword ptr [78844A77A1E0]
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       near ptr M05_L15
       mov       rcx,[rbp-30]
       lea       rdi,[rdi+rcx*4+10]
       or        dword ptr [rdi],2
       mov       byte ptr [r14],1
       mov       [rbp-38],rax
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [78844A77D170]; Precode of System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        short M05_L10
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       near ptr M05_L15
       mov       rax,[rbp-30]
       lea       rdi,[rdi+rax*4+10]
       or        dword ptr [rdi],4
M05_L10:
       mov       rdi,[rbp-38]
       call      qword ptr [78844A77D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,0F
       je        short M05_L12
       mov       rdi,[rbp-38]
       call      qword ptr [78844A77D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,1B
       je        short M05_L11
       mov       rdi,[rbp-38]
       call      qword ptr [78844A77D0E8]; Precode of System.RuntimeType.get_IsActualValueType()
       test      eax,eax
       je        short M05_L13
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       short M05_L15
       mov       rax,[rbp-30]
       lea       rdi,[rdi+rax*4+10]
       or        dword ptr [rdi],3
       mov       rdi,[rbp-38]
       call      qword ptr [78844A77D170]; Precode of System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        short M05_L13
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M05_L15
       mov       rcx,[rbp-30]
       lea       rcx,[rax+rcx*4+10]
       or        dword ptr [rcx],4
       jmp       short M05_L13
M05_L11:
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M05_L15
       mov       rcx,[rbp-30]
       lea       rcx,[rax+rcx*4+10]
       or        dword ptr [rcx],1
       jmp       short M05_L13
M05_L12:
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M05_L15
       mov       rcx,[rbp-30]
       lea       rax,[rax+rcx*4+10]
       or        dword ptr [rax],3
M05_L13:
       inc       r12d
       cmp       r12d,r13d
       jl        near ptr M05_L07
M05_L14:
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M05_L15:
       call      qword ptr [78844A76D0C8]
       int       3
; Total bytes of code 594
```
```assembly
; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       xor       r15d,r15d
       mov       rdi,rbx
       cmp       [rdi],edi
       call      qword ptr [78844A786648]; Precode of System.Reflection.RuntimeMethodInfo.get_DeclaringType()
       mov       r14,rax
       mov       rdi,rbx
       call      qword ptr [78844A786670]; Precode of System.Reflection.RuntimeMethodInfo.get_ContainsGenericParameters()
       test      eax,eax
       jne       near ptr M06_L05
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M06_L00
       mov       rdi,rbx
       call      qword ptr [78844A786690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M06_L00:
       mov       rdi,[rax+18]
       call      qword ptr [78844A786698]; Precode of System.Reflection.RuntimeMethodInfo.<ComputeAndUpdateInvocationFlags>g__IsDisallowedByRefType|96_0(System.Type)
       test      eax,eax
       jne       near ptr M06_L05
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M06_L01
       mov       rdi,rbx
       call      qword ptr [78844A786690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M06_L01:
       test      byte ptr [rax+34],2
       jne       short M06_L05
       test      r14,r14
       je        short M06_L03
       mov       rdi,r14
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       test      eax,eax
       jne       short M06_L02
       mov       rdi,r14
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       mov       edi,100
       test      eax,eax
       cmovne    r15d,edi
       jmp       short M06_L03
M06_L02:
       mov       r15d,2
M06_L03:
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M06_L04
       mov       rdi,rbx
       call      qword ptr [78844A786690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M06_L04:
       mov       rdi,[rax+18]
       cmp       [rdi],edi
       call      qword ptr [78844A77D110]; Precode of System.RuntimeType.get_IsByRefLike()
       mov       ecx,r15d
       or        ecx,100
       test      eax,eax
       cmovne    r15d,ecx
       jmp       short M06_L06
M06_L05:
       mov       r15d,2
M06_L06:
       mov       eax,r15d
       or        eax,1
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 233
```
```assembly
; System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,98
       lea       rbp,[rsp+0C0]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rsi
       mov       rdi,[rdi+8]
       mov       [rbp-40],rdi
       lea       rdi,[rbp-38]
       mov       [rbp-0A4],rdi
       mov       rsi,rdx
       mov       [rbp-0AC],rsi
       lea       rdx,[rbp-40]
       mov       [rbp-0B4],rdx
       lea       r8,[rbp-30]
       mov       [rbp-0BC],r8
       xor       ecx,ecx
       mov       [rbp-9C],ecx
       lea       rdi,[rbp-98]
       call      qword ptr [78844A76D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-0A4]
       mov       rsi,[rbp-0AC]
       mov       rdx,[rbp-0B4]
       mov       r8,[rbp-0BC]
       mov       ecx,[rbp-9C]
       call      qword ptr [rax]
       lea       rdi,[rbp-98]
       call      qword ptr [78844A76D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-30]
       add       rsp,98
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 185
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       mov       [rbp-30],rsi
       mov       [rbp-94],rdi
       lea       rdx,[rbp-30]
       mov       [rbp-9C],rdx
       xor       esi,esi
       mov       [rbp-8C],esi
       lea       rdi,[rbp-88]
       call      qword ptr [78844A76D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-94]
       mov       rdx,[rbp-9C]
       mov       esi,[rbp-8C]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rdi,[rbp-88]
       call      qword ptr [78844A76D128]; CORINFO_HELP_JIT_PINVOKE_END
       xor       eax,eax
       test      ebx,ebx
       cmovne    rax,[rbp-30]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 133
```
```assembly
; System.Reflection.RuntimeMethodInfo.get_DeclaringType()
       mov       rax,[rdi+8]
       cmp       byte ptr [rax+9C],0
       jne       short M09_L00
       mov       rax,[rdi+38]
       ret
M09_L00:
       xor       eax,eax
       ret
; Total bytes of code 21
```
```assembly
; System.Object.GetType()
       push      rbx
       mov       rbx,rdi
       mov       rdi,[rbx]
       mov       rax,[rdi+20]
       add       rax,10
       mov       rax,[rax]
       test      rax,rax
       jne       short M10_L00
       call      qword ptr [78844AB25C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
M10_L00:
       nop
       pop       rbx
       ret
; Total bytes of code 32
```
```assembly
; System.Reflection.MethodInvokerCommon.DetermineStrategy_RefArgs(InvokerStrategy ByRef, InvokeFunc_RefArgs ByRef, System.Reflection.MethodBase, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       mov       [rbp-30],rsi
       mov       [rbp-38],rdx
       mov       rbx,rdi
       mov       r13d,ecx
       mov       [rbp-28],rbx
       test      byte ptr [rbx],10
       mov       r14,[rbp-38]
       mov       r15,[rbp-30]
       jne       short M11_L01
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       jne       short M11_L05
       mov       [rbp-30],r15
       mov       [rbp-38],r14
M11_L00:
       call      qword ptr [78844A794BC8]
       test      eax,eax
       mov       r14,[rbp-38]
       mov       r15,[rbp-30]
       je        short M11_L03
M11_L01:
       call      qword ptr [78844A76D608]
       cmp       byte ptr [rax],0
       je        short M11_L02
       movzx     esi,r13b
       mov       rdi,r14
       call      qword ptr [78844A786948]; Precode of System.Reflection.InvokerEmitUtil.CreateInvokeDelegate_RefArgs(System.Reflection.MethodBase, Boolean)
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [78844A76D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
M11_L02:
       mov       rbx,[rbp-28]
       or        dword ptr [rbx],20
       jmp       short M11_L04
M11_L03:
       mov       rbx,[rbp-28]
       or        dword ptr [rbx],10
M11_L04:
       add       rsp,20
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M11_L05:
       call      qword ptr [78844A76D130]; CORINFO_HELP_POLL_GC
       mov       [rbp-30],r15
       mov       [rbp-38],r14
       jmp       short M11_L00
; Total bytes of code 167
```
```assembly
; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       mov       rax,[r15+30]
       test      rax,rax
       jne       short M12_L00
       mov       rdi,r15
       call      qword ptr [78844A786690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M12_L00:
       mov       r14,[rax+8]
       mov       r13,r14
       lea       rdi,[rbx+30]
       mov       rsi,r15
       call      qword ptr [78844A76D0D8]; CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+28]
       mov       rsi,r13
       call      qword ptr [78844A76D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       ecx,[r14+8]
       mov       [rbx+40],ecx
       lea       rcx,[rbx+44]
       lea       rsi,[rbx+38]
       lea       rdx,[rbx+20]
       mov       rdi,r13
       call      qword ptr [78844A7869A8]; Precode of System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[r15+30]
       test      rsi,rsi
       jne       short M12_L01
       mov       rdi,r15
       call      qword ptr [78844A786690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M12_L01:
       lea       rdi,[rbx+8]
       call      qword ptr [78844A76D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       rdi,r15
       call      qword ptr [78844A786678]; Precode of System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       [rbx+3C],eax
       call      qword ptr [78844A7768C0]
       mov       r15,rax
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [78844A77AFF8]
       lea       rdi,[rbx+18]
       mov       rsi,r15
       call      qword ptr [78844A76D0D8]; CORINFO_HELP_ASSIGN_REF
       nop
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 185
```
```assembly
; System.Reflection.MethodBaseInvoker.InvokeWithFewArgs(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,98
       lea       rbp,[rsp+0C0]
       xorps     xmm8,xmm8
       mov       rax,0FFFFFFFFFFFFFF70
M13_L00:
       movaps    [rbp+rax-30],xmm8
       movaps    [rbp+rax-20],xmm8
       movaps    [rbp+rax-10],xmm8
       add       rax,30
       jne       short M13_L00
       mov       [rbp-2C],edx
       mov       rbx,rdi
       mov       r12,rsi
       mov       r14,rcx
       mov       r15,r8
       mov       r13,r9
       mov       eax,[rbx+40]
       mov       r9d,eax
       cmp       r9d,4
       ja        near ptr M13_L31
       mov       [rbp-7C],r9d
       mov       [rbp-80],eax
       test      byte ptr [rbx+38],2
       jne       short M13_L01
       movzx     ecx,byte ptr [rbx+44]
       mov       rdx,[rbx+30]
       lea       rsi,[rbx+10]
       lea       rdi,[rbx+38]
       mov       r8d,1
       call      qword ptr [78844A7869C0]; Precode of System.Reflection.MethodInvokerCommon.DetermineStrategy_ObjSpanArgs(InvokerStrategy ByRef, InvokeFunc_ObjSpanArgs ByRef, System.Reflection.MethodBase, Boolean, Boolean)
M13_L01:
       test      r15,r15
       je        short M13_L02
       lea       rcx,[r15+10]
       mov       edx,[r15+8]
       jmp       short M13_L03
M13_L02:
       xor       ecx,ecx
       xor       edx,edx
M13_L03:
       mov       [rbp-0B0],rcx
       mov       [rbp-84],edx
       xor       edi,edi
       cmp       edi,edx
       jge       near ptr M13_L11
M13_L04:
       mov       esi,edi
       mov       [rbp-90],rsi
       mov       r10,[rcx+rsi*8]
       mov       [rbp-68],r10
       mov       r10,[rbx+28]
       mov       [rbp-5C],edi
       cmp       edi,[r10+8]
       jae       near ptr M13_L32
       mov       r10,[r10+rsi*8+10]
       mov       [rbp-0A0],r10
       mov       r11,[rbp-68]
       mov       [rbp-0C0],r11
       call      qword ptr [78844A76D6E0]
       mov       r11,[rbp-0C0]
       cmp       r11,[rax+10]
       jne       short M13_L05
       mov       rdi,[rbx+30]
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       mov       ecx,[rbp-5C]
       cmp       ecx,edx
       jae       near ptr M13_L32
       mov       rdx,[rbp-90]
       mov       rdi,[rax+rdx*8]
       mov       rsi,[rbp-0A0]
       call      qword ptr [78844A7860F8]
       mov       [rbp-68],rax
       mov       eax,[rbp-5C]
       cmp       eax,[rbp-80]
       jae       near ptr M13_L32
       lea       rdi,[rbp-38]
       mov       rdx,[rbp-90]
       mov       byte ptr [rdi+rdx],1
M13_L05:
       cmp       qword ptr [rbp-68],0
       je        short M13_L08
       mov       rdi,[rbp-68]
       call      qword ptr [78844A77CB10]; Precode of System.Object.GetType()
       mov       rcx,[rbp-0A0]
       cmp       rax,rcx
       jne       short M13_L06
       mov       eax,[rbp-5C]
       jmp       near ptr M13_L10
M13_L06:
       lea       rsi,[rbp-68]
       mov       rdi,rcx
       call      qword ptr [78844A786160]
       test      eax,eax
       jne       short M13_L07
       mov       eax,[rbp-5C]
       jmp       short M13_L09
M13_L07:
       mov       eax,[rbp-5C]
       mov       r9d,[rbp-80]
       cmp       eax,r9d
       jae       near ptr M13_L32
       lea       rsi,[rbp-38]
       mov       r10,[rbp-90]
       mov       byte ptr [rsi+r10],1
       jmp       short M13_L10
M13_L08:
       mov       rsi,[rbx+20]
       mov       eax,[rbp-5C]
       cmp       eax,[rsi+8]
       jae       near ptr M13_L32
       mov       rdx,[rbp-90]
       test      byte ptr [rsi+rdx*4+10],2
       je        short M13_L10
M13_L09:
       mov       [rbp-5C],eax
       cmp       eax,[rbp-80]
       jae       near ptr M13_L32
       lea       r9,[rbp-38]
       mov       [rbp-0B8],r9
       lea       rsi,[rbp-68]
       mov       rdi,[rbp-0A0]
       mov       rdx,r14
       mov       rcx,r13
       mov       r8d,[rbp-2C]
       cmp       [rdi],edi
       call      qword ptr [78844A77D260]
       mov       r9,[rbp-0B8]
       mov       rdi,[rbp-90]
       mov       [r9+rdi],al
       mov       eax,[rbp-5C]
M13_L10:
       mov       [rbp-5C],eax
       cmp       eax,[rbp-7C]
       jae       near ptr M13_L32
       lea       rdi,[rbp-58]
       mov       rdx,[rbp-90]
       lea       rdi,[rdi+rdx*8]
       mov       rsi,[rbp-68]
       call      qword ptr [78844A76D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       eax,[rbp-5C]
       inc       eax
       mov       edx,[rbp-84]
       cmp       eax,edx
       mov       edi,eax
       mov       rcx,[rbp-0B0]
       jl        near ptr M13_L04
M13_L11:
       xor       edx,edx
       mov       [rbp-68],rdx
       cmp       qword ptr [rbx+10],0
       jne       short M13_L12
       lea       rdx,[rbp-58]
       mov       ecx,[rbp-7C]
       mov       rdi,rbx
       mov       rsi,r12
       mov       r8d,[rbp-2C]
       call      qword ptr [78844A786150]; Precode of System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(System.Object, System.Span`1<System.Object>, System.Reflection.BindingFlags)
       mov       r14,rax
       jmp       short M13_L13
M13_L12:
       mov       rax,[rbx+10]
       lea       rdx,[rbp-58]
       mov       ecx,[rbp-7C]
       mov       rsi,r12
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r14,rax
M13_L13:
       mov       r13d,[rbp-7C]
       mov       r12d,[rbp-80]
       xor       eax,eax
       mov       edx,[r15+8]
       mov       ecx,edx
       test      ecx,ecx
       jle       near ptr M13_L22
       mov       [rbp-88],ecx
       cmp       ecx,r12d
       jg        near ptr M13_L30
M13_L14:
       lea       rdx,[rbp-38]
       mov       esi,eax
       cmp       byte ptr [rdx+rsi],0
       je        near ptr M13_L21
       mov       r13,[rbx+20]
       cmp       eax,[r13+8]
       jae       near ptr M13_L32
       mov       edx,eax
       test      byte ptr [r13+rdx*4+10],4
       jne       short M13_L15
       lea       rdx,[rbp-58]
       mov       esi,eax
       mov       rdx,[rdx+rsi*8]
       mov       [rbp-6C],eax
       mov       esi,eax
       mov       rdi,r15
       call      qword ptr [78844A76D0F8]; Precode of System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       jmp       short M13_L21
M13_L15:
       lea       rdi,[rbp-58]
       mov       [rbp-6C],eax
       mov       edx,eax
       mov       r13,[rdi+rdx*8]
       test      r13,r13
       je        short M13_L19
       mov       r12,[r13]
       mov       edi,[r12]
       and       edi,0F0000
       cmp       edi,50000
       jne       short M13_L18
       add       r13,8
       cmp       byte ptr [r13],0
       je        short M13_L16
       mov       rdi,r12
       call      qword ptr [78844A785CD8]
       mov       rdi,rax
       mov       esi,[r12+38]
       add       rsi,r13
       call      qword ptr [78844A785BC0]
       mov       rdx,rax
       jmp       short M13_L17
M13_L16:
       xor       edx,edx
M13_L17:
       jmp       short M13_L20
M13_L18:
       mov       rdx,r13
       jmp       short M13_L20
M13_L19:
       xor       edx,edx
M13_L20:
       mov       esi,[rbp-6C]
       mov       rdi,r15
       call      qword ptr [78844A76D0F8]; Precode of System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
M13_L21:
       inc       eax
       cmp       [rbp-88],eax
       jg        near ptr M13_L14
M13_L22:
       mov       rax,r14
       add       rsp,98
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M13_L23:
       cmp       eax,r13d
       jae       near ptr M13_L32
       lea       rdi,[rbp-58]
       mov       [rbp-6C],eax
       mov       edx,eax
       mov       rdi,[rdi+rdx*8]
       test      rdi,rdi
       je        short M13_L27
       mov       rdx,[rdi]
       mov       esi,[rdx]
       and       esi,0F0000
       cmp       esi,50000
       jne       short M13_L26
       add       rdi,8
       mov       rsi,rdi
       mov       [rbp-0A8],rsi
       cmp       byte ptr [rsi],0
       je        short M13_L24
       mov       [rbp-78],rdx
       mov       rdi,rdx
       call      qword ptr [78844A785CD8]
       mov       rdi,rax
       mov       rsi,[rbp-78]
       mov       esi,[rsi+38]
       add       rsi,[rbp-0A8]
       call      qword ptr [78844A785BC0]
       mov       rdx,rax
       jmp       short M13_L25
M13_L24:
       xor       edx,edx
M13_L25:
       jmp       short M13_L28
M13_L26:
       mov       rdx,rdi
       jmp       short M13_L28
M13_L27:
       xor       edx,edx
M13_L28:
       mov       esi,[rbp-6C]
       mov       rdi,r15
       call      qword ptr [78844A76D0F8]; Precode of System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
M13_L29:
       inc       eax
       mov       ecx,[rbp-88]
       cmp       ecx,eax
       mov       [rbp-88],ecx
       jle       near ptr M13_L22
M13_L30:
       cmp       eax,r12d
       jae       short M13_L32
       lea       rdx,[rbp-38]
       mov       esi,eax
       cmp       byte ptr [rdx+rsi],0
       je        short M13_L29
       mov       rdx,[rbx+20]
       cmp       eax,[rdx+8]
       jae       short M13_L32
       mov       esi,eax
       test      byte ptr [rdx+rsi*4+10],4
       jne       near ptr M13_L23
       cmp       eax,r13d
       jae       short M13_L32
       lea       rdx,[rbp-58]
       mov       esi,eax
       mov       rdx,[rdx+rsi*8]
       mov       [rbp-6C],eax
       mov       esi,eax
       mov       rdi,r15
       call      qword ptr [78844A76D0F8]; Precode of System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-6C]
       jmp       short M13_L29
M13_L31:
       call      qword ptr [78844A780930]
       int       3
M13_L32:
       call      qword ptr [78844A76D0C8]
       int       3
       push      rax
       call      qword ptr [78844A7790D8]
       mov       rsi,rax
       test      rsi,rsi
       jne       short M13_L33
       xor       eax,eax
       jmp       short M13_L34
M13_L33:
       mov       [rbp-98],rsi
       test      dword ptr [rbp-2C],2000000
       sete      al
       movzx     eax,al
M13_L34:
       add       rsp,8
       ret
       push      rax
       call      qword ptr [78844A776958]
       mov       r15,rax
       mov       rdi,r15
       mov       rsi,[rbp-98]
       call      qword ptr [78844A786B70]
       mov       rdi,r15
       call      qword ptr [78844A76D0B0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 1236
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       push      rbp
       mov       rbp,rsp
       test      rsi,rsi
       je        short M14_L02
       mov       rax,[rsi]
       cmp       rax,rdi
       je        short M14_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M14_L02
M14_L00:
       test      rax,rax
       je        short M14_L01
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M14_L02
       test      rax,rax
       je        short M14_L01
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M14_L02
       test      rax,rax
       jne       short M14_L03
M14_L01:
       xor       esi,esi
M14_L02:
       mov       rax,rsi
       pop       rbp
       ret
M14_L03:
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M14_L02
       test      rax,rax
       je        short M14_L01
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M14_L02
       jmp       short M14_L00
; Total bytes of code 91
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.Unbox_Helper(System.Runtime.CompilerServices.MethodTable*, System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       r15,rdi
       mov       rbx,rsi
       mov       r14,[rbx]
       mov       edi,[r15]
       and       edi,0E0000
       cmp       edi,60000
       jne       short M15_L00
       mov       edi,[r14]
       and       edi,0E0000
       cmp       edi,60000
       jne       short M15_L00
       mov       rdi,r15
       call      qword ptr [78844A785CC8]
       mov       r13d,eax
       mov       rdi,r14
       call      qword ptr [78844A785CC8]
       cmp       r13d,eax
       jne       short M15_L00
       lea       rax,[rbx+8]
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M15_L00:
       mov       rdi,rbx
       mov       rsi,r15
       call      qword ptr [78844A785B38]
       int       3
; Total bytes of code 108
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rbp
       push      r15
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+20]
       mov       [rbp-18],rdi
       mov       rbx,rsi
       call      qword ptr [78844A771B58]
       mov       r15,rax
       mov       rdi,rax
       call      qword ptr [78844A76D148]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [78844A77C0B0]
       mov       rcx,rax
       test      rcx,rcx
       je        short M16_L00
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M16_L00
       mov       rsi,rax
       call      qword ptr [78844A76D180]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M16_L00:
       mov       rax,rcx
       add       rsp,10
       pop       rbx
       pop       r15
       pop       rbp
       ret
; Total bytes of code 95
```
```assembly
; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-90],rdi
       lea       rsi,[rbp-30]
       mov       [rbp-98],rsi
       lea       rdi,[rbp-88]
       call      qword ptr [78844A76D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-90]
       mov       rsi,[rbp-98]
       call      qword ptr [rax]
       lea       rdi,[rbp-88]
       call      qword ptr [78844A76D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-30]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 114
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.TypedConstruction()
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       rdi,7CFA3D0009A8
       mov       rbx,[rdi]
       test      rbx,rbx
       je        near ptr M00_L01
M00_L00:
       mov       rdi,offset MT_Digitemal.DynamicComparer.DynamicComparer<ComparisonBenchmarks+Item>+<>c__DisplayClass26_0<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       xor       edi,edi
       mov       [r15+8],rdi
       lea       rdi,[r15+10]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+18],0
       cmp       qword ptr [r15+10],0
       je        near ptr M00_L02
       mov       rdi,7CFA3D000838
       mov       rsi,[rdi]
       lea       rdi,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, ComparisonBenchmarks+Item, System.Int32>[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, ComparisonBenchmarks+Item, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       lea       rdi,[r14+8]
       mov       rsi,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass26_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
       mov       [r14+18],rdi
       lea       rdi,[rbx+10]
       mov       rsi,r14
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_Digitemal.DynamicComparer.DynamicComparer<ComparisonBenchmarks+Item>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       lea       rdi,[r15+8]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rbx+10]
       lea       rdi,[r15+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+28],0
       mov       rax,r15
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L01:
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rsi,7CFA3D000988
       mov       rsi,[rsi]
       mov       rdi,rbx
       mov       rdx,7D199FBB0738
       call      qword ptr [7D199EB16E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,7CFA3D0009A8
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L02:
       mov       rdi,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       edi,157
       mov       rsi,7D199F6CE730
       call      qword ptr [7D199EB1EF40]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7D199F49D950]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 382
```
```assembly
; Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass26_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
       push      rbp
       sub       rsp,70
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm8,xmm8,xmm8
       vmovdqu   ymmword ptr [rbp-60],ymm8
       vmovdqu   ymmword ptr [rbp-40],ymm8
       mov       [rbp-8],rdi
       mov       [rbp-10],rdi
       mov       [rbp-18],rsi
       mov       [rbp-20],rdx
       mov       rax,[rbp-10]
       mov       rax,[rax+8]
       mov       [rbp-30],rax
       mov       rax,[rbp-10]
       mov       rax,[rax+10]
       mov       [rbp-60],rax
       mov       rax,[rbp-60]
       mov       rsi,[rbp-18]
       mov       rdi,[rax+8]
       mov       rax,[rbp-60]
       call      qword ptr [rax+18]
       mov       [rbp-34],eax
       mov       rax,[rbp-10]
       mov       rax,[rax+10]
       mov       [rbp-68],rax
       mov       rax,[rbp-68]
       mov       rsi,[rbp-20]
       mov       rdi,[rax+8]
       mov       rax,[rbp-68]
       call      qword ptr [rax+18]
       mov       [rbp-44],eax
       mov       edx,[rbp-44]
       mov       rdi,[rbp-30]
       mov       esi,[rbp-34]
       mov       r11,7D199DC504D8
       call      qword ptr [r11]
       mov       [rbp-24],eax
       mov       rax,[rbp-10]
       movzx     eax,byte ptr [rax+18]
       test      eax,eax
       jne       short M01_L00
       mov       eax,[rbp-24]
       add       rsp,70
       pop       rbp
       ret
M01_L00:
       mov       rax,[rbp-10]
       mov       rax,[rax]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       je        short M01_L01
       mov       rax,[rbp-58]
       mov       [rbp-40],rax
       jmp       short M01_L02
M01_L01:
       mov       rdi,[rbp-50]
       mov       rsi,7D199FB0F148
       call      qword ptr [7D199EB1F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-40],rax
M01_L02:
       mov       rdi,[rbp-40]
       mov       esi,[rbp-24]
       call      qword ptr [7D199FB2C090]
       nop
       add       rsp,70
       pop       rbp
       ret
; Total bytes of code 265
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      r15
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       r15,rdx
       test      rsi,rsi
       je        short M02_L00
       lea       rdi,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],r15
       add       rsp,8
       pop       rbx
       pop       r15
       ret
M02_L00:
       call      qword ptr [7D199FBB7E40]
       int       3
; Total bytes of code 43
```
```assembly
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0B0]
       mov       rdx,rsi
       mov       [rbp-8C],rdx
       mov       rsi,rdi
       mov       [rbp-94],rsi
       xor       edi,edi
       mov       [rbp-9C],rdi
       mov       ecx,0FFFFFFFF
       mov       [rbp-84],ecx
       xor       r8d,r8d
       mov       [rbp-0A4],r8
       lea       rdi,[rbp-80]
       call      qword ptr [7D199E75D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdx,[rbp-8C]
       mov       rsi,[rbp-94]
       mov       rdi,[rbp-9C]
       mov       ecx,[rbp-84]
       mov       r8,[rbp-0A4]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rdi,[rbp-80]
       call      qword ptr [7D199E75D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       add       rsp,88
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 162
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rbp
       push      r15
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+20]
       mov       [rbp-18],rdi
       mov       rbx,rsi
       call      qword ptr [7D199E761B58]
       mov       r15,rax
       mov       rdi,rax
       call      qword ptr [7D199E75D148]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [7D199E76C0B0]
       mov       rcx,rax
       test      rcx,rcx
       je        short M04_L00
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M04_L00
       mov       rsi,rax
       call      qword ptr [7D199E75D180]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M04_L00:
       mov       rax,rcx
       add       rsp,10
       pop       rbx
       pop       r15
       pop       rbp
       ret
; Total bytes of code 95
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.TypedCompositeConstruction()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       push      rax
       lea       rbp,[rsp+30]
       mov       rdi,728F550009B0
       mov       rbx,[rdi]
       test      rbx,rbx
       je        near ptr M00_L03
M00_L00:
       mov       rdi,offset MT_Digitemal.DynamicComparer.DynamicComparer<ComparisonBenchmarks+Item>+<>c__DisplayClass26_0<System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       xor       edi,edi
       mov       [r15+8],rdi
       lea       rdi,[r15+10]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r15+18],0
       cmp       qword ptr [r15+10],0
       je        near ptr M00_L04
       mov       rdi,728F55000838
       mov       rsi,[rdi]
       lea       rdi,[r15+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, ComparisonBenchmarks+Item, System.Int32>[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, ComparisonBenchmarks+Item, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       lea       rdi,[r14+8]
       mov       rsi,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass26_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
       mov       [r14+18],rdi
       lea       rdi,[rbx+10]
       mov       rsi,r14
       call      CORINFO_HELP_ASSIGN_REF
       mov       r15,offset MT_Digitemal.DynamicComparer.DynamicComparer<ComparisonBenchmarks+Item>
       mov       rdi,r15
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       lea       rdi,[r14+8]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rbx+10]
       lea       rdi,[r14+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r14+28],0
       mov       rdi,728F550009B8
       mov       rbx,[rdi]
       test      rbx,rbx
       je        near ptr M00_L05
M00_L01:
       mov       rdi,offset MT_Digitemal.DynamicComparer.DynamicComparer<ComparisonBenchmarks+Item>+<>c__DisplayClass26_0<System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,728F55000068
       mov       rsi,[rdi]
       lea       rdi,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[r13+10]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r13+18],0
       cmp       qword ptr [r13+10],0
       je        near ptr M00_L06
       cmp       qword ptr [r13+8],0
       je        near ptr M00_L07
M00_L02:
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, ComparisonBenchmarks+Item, System.Int32>[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rbx,rax
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, ComparisonBenchmarks+Item, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       lea       rdi,[r12+8]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,72AEB69C0840
       mov       [r12+18],rdi
       lea       rdi,[rbx+10]
       mov       rsi,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,r15
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       lea       rdi,[r13+8]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rsi,[rbx+10]
       lea       rdi,[r13+10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       byte ptr [r13+28],0
       mov       rdi,r15
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       movzx     r15d,byte ptr [r14+28]
       lea       rdi,[rbx+18]
       mov       rsi,r14
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+20]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+28],r15b
       mov       rax,rbx
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M00_L03:
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, System.Int32>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rsi,728F55000988
       mov       rsi,[rsi]
       mov       rdi,rbx
       mov       rdx,72AEB69C0768
       call      qword ptr [72AEB5926E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,728F550009B0
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L00
M00_L04:
       mov       rdi,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       edi,157
       mov       rsi,72AEB64DE730
       call      qword ptr [72AEB592EF40]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [72AEB62AD950]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L05:
       mov       rdi,offset MT_System.Func<ComparisonBenchmarks+Item, System.String>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rsi,728F55000988
       mov       rsi,[rsi]
       mov       rdi,rbx
       mov       rdx,72AEB69C0780
       call      qword ptr [72AEB5926E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,728F550009B8
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L01
M00_L06:
       mov       rdi,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       edi,157
       mov       rsi,72AEB64DE730
       call      qword ptr [72AEB592EF40]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [72AEB62AD950]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M00_L07:
       mov       rdi,728F55000840
       mov       rsi,[rdi]
       lea       rdi,[r13+8]
       call      CORINFO_HELP_ASSIGN_REF
       jmp       near ptr M00_L02
; Total bytes of code 820
```
```assembly
; Digitemal.DynamicComparer.DynamicComparer`1+<>c__DisplayClass26_0`1[[System.__Canon, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]].<CreateTyped>b__0(System.__Canon, System.__Canon)
       push      rbp
       sub       rsp,70
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-68],rax
       vxorps    xmm8,xmm8,xmm8
       vmovdqu   ymmword ptr [rbp-60],ymm8
       vmovdqu   ymmword ptr [rbp-40],ymm8
       mov       [rbp-8],rdi
       mov       [rbp-10],rdi
       mov       [rbp-18],rsi
       mov       [rbp-20],rdx
       mov       rax,[rbp-10]
       mov       rax,[rax+8]
       mov       [rbp-30],rax
       mov       rax,[rbp-10]
       mov       rax,[rax+10]
       mov       [rbp-60],rax
       mov       rax,[rbp-60]
       mov       rsi,[rbp-18]
       mov       rdi,[rax+8]
       mov       rax,[rbp-60]
       call      qword ptr [rax+18]
       mov       [rbp-34],eax
       mov       rax,[rbp-10]
       mov       rax,[rax+10]
       mov       [rbp-68],rax
       mov       rax,[rbp-68]
       mov       rsi,[rbp-20]
       mov       rdi,[rax+8]
       mov       rax,[rbp-68]
       call      qword ptr [rax+18]
       mov       [rbp-44],eax
       mov       edx,[rbp-44]
       mov       rdi,[rbp-30]
       mov       esi,[rbp-34]
       mov       r11,72AEB4A604D8
       call      qword ptr [r11]
       mov       [rbp-24],eax
       mov       rax,[rbp-10]
       movzx     eax,byte ptr [rax+18]
       test      eax,eax
       jne       short M01_L00
       mov       eax,[rbp-24]
       add       rsp,70
       pop       rbp
       ret
M01_L00:
       mov       rax,[rbp-10]
       mov       rax,[rax]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-58],rax
       cmp       qword ptr [rbp-58],0
       je        short M01_L01
       mov       rax,[rbp-58]
       mov       [rbp-40],rax
       jmp       short M01_L02
M01_L01:
       mov       rdi,[rbp-50]
       mov       rsi,72AEB691F148
       call      qword ptr [72AEB592F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-40],rax
M01_L02:
       mov       rdi,[rbp-40]
       mov       esi,[rbp-24]
       call      qword ptr [72AEB693C090]
       nop
       add       rsp,70
       pop       rbp
       ret
; Total bytes of code 265
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      r15
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       r15,rdx
       test      rsi,rsi
       je        short M02_L00
       lea       rdi,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],r15
       add       rsp,8
       pop       rbx
       pop       r15
       ret
M02_L00:
       call      qword ptr [72AEB69C7F60]
       int       3
; Total bytes of code 43
```
```assembly
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0B0]
       mov       rdx,rsi
       mov       [rbp-8C],rdx
       mov       rsi,rdi
       mov       [rbp-94],rsi
       xor       edi,edi
       mov       [rbp-9C],rdi
       mov       ecx,0FFFFFFFF
       mov       [rbp-84],ecx
       xor       r8d,r8d
       mov       [rbp-0A4],r8
       lea       rdi,[rbp-80]
       call      qword ptr [72AEB556D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdx,[rbp-8C]
       mov       rsi,[rbp-94]
       mov       rdi,[rbp-9C]
       mov       ecx,[rbp-84]
       mov       r8,[rbp-0A4]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rdi,[rbp-80]
       call      qword ptr [72AEB556D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       add       rsp,88
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 162
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rbp
       push      r15
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+20]
       mov       [rbp-18],rdi
       mov       rbx,rsi
       call      qword ptr [72AEB5571B58]
       mov       r15,rax
       mov       rdi,rax
       call      qword ptr [72AEB556D148]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [72AEB557C0B0]
       mov       rcx,rax
       test      rcx,rcx
       je        short M04_L00
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M04_L00
       mov       rsi,rax
       call      qword ptr [72AEB556D180]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M04_L00:
       mov       rax,rcx
       add       rsp,10
       pop       rbx
       pop       r15
       pop       rbp
       ret
; Total bytes of code 95
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.WarmDynamicConstruction()
       mov       rdi,offset MT_Digitemal.DynamicComparer.DynamicComparer<ComparisonBenchmarks+Item>
       mov       rsi,7BC8F08079E0
       xor       edx,edx
       xor       ecx,ecx
       jmp       qword ptr [7BC8770A76C0]; Digitemal.DynamicComparer.DynamicComparer`1[[System.__Canon, System.Private.CoreLib]].CreateDynamicPath(System.String, Digitemal.DynamicComparer.NullOrdering, Boolean)
; Total bytes of code 30
```
```assembly
; Digitemal.DynamicComparer.DynamicComparer`1[[System.__Canon, System.Private.CoreLib]].CreateDynamicPath(System.String, Digitemal.DynamicComparer.NullOrdering, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,158
       lea       rbp,[rsp+180]
       vxorps    xmm8,xmm8,xmm8
       vmovdqu   ymmword ptr [rbp-0C0],ymm8
       vmovdqu   ymmword ptr [rbp-0A0],ymm8
       vmovdqu   ymmword ptr [rbp-80],ymm8
       vmovdqu   ymmword ptr [rbp-60],ymm8
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp-30],rdi
       mov       r15,rdi
       mov       rbx,rsi
       mov       r14d,edx
       mov       r13d,ecx
       cmp       r14d,2
       ja        near ptr M01_L60
       mov       rdi,[r15+30]
       mov       rdi,[rdi+8]
       mov       r12,[rdi+10]
       test      r12,r12
       je        near ptr M01_L04
M01_L00:
       test      rbx,rbx
       je        near ptr M01_L62
       mov       eax,[rbx+8]
       mov       [rbp-0A4],eax
       mov       edi,0C
       lea       ecx,[rax+1]
M01_L01:
       dec       ecx
       je        near ptr M01_L62
       movzx     edx,word ptr [rbx+rdi]
       cmp       edx,100
       jge       near ptr M01_L05
       mov       edx,edx
       mov       rsi,7BC875711DC8
       test      byte ptr [rsi+rdx],80
       jne       near ptr M01_L61
M01_L02:
       mov       rdi,[r12+18]
       mov       rdi,[rdi]
       call      System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       [rbp-0D8],rax
       mov       rdi,7BA9150009D8
       mov       rcx,[rdi]
       mov       rdi,7BA9150009C8
       mov       rdx,[rdi]
       mov       [rbp-0E0],rdx
       test      rcx,rcx
       je        near ptr M01_L63
M01_L03:
       mov       rdx,[rbp-0E0]
       mov       [rbp-108],rdx
       mov       rax,[rbp-0D8]
       mov       [rbp-110],rax
       mov       [rbp-100],rcx
       test      rax,rax
       jne       near ptr M01_L06
       mov       edi,4
       call      qword ptr [7BC87651FA98]
       int       3
M01_L04:
       mov       rdi,r15
       mov       rsi,7BC8770E0580
       call      qword ptr [7BC87651F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r12,rax
       jmp       near ptr M01_L00
M01_L05:
       mov       esi,edx
       shr       esi,9
       mov       r8,7BC8757124B0
       movzx     esi,byte ptr [r8+rsi]
       shl       esi,6
       mov       r8d,edx
       shr       r8d,3
       and       r8d,3E
       add       esi,r8d
       mov       r8,7BC87570FFE8
       movzx     esi,word ptr [r8+rsi]
       shl       esi,4
       and       edx,0F
       add       edx,esi
       mov       rsi,7BC875718220
       movzx     edx,byte ptr [rsi+rdx]
       mov       rsi,7BC875720BA0
       cmp       byte ptr [rsi+rdx],0
       jl        near ptr M01_L61
       jmp       near ptr M01_L02
M01_L06:
       mov       rsi,[rdx+10]
       mov       [rbp-118],rsi
       cmp       [rsi],sil
       mov       rdi,rax
       call      00007BC8F48EB6D0
       mov       edi,eax
       test      edi,edi
       je        near ptr M01_L66
       and       edi,7FFFFFFF
       mov       rax,[rbp-118]
       mov       rsi,[rax+10]
       mov       rcx,rsi
       mov       esi,[rsi+8]
       dec       esi
       and       esi,edi
       cmp       esi,[rcx+8]
       jae       near ptr M01_L79
       mov       ecx,[rcx+rsi*4+10]
       cmp       ecx,0FFFFFFFF
       je        near ptr M01_L65
M01_L07:
       mov       rsi,[rax+18]
       mov       rdx,rsi
       cmp       ecx,[rdx+8]
       jae       near ptr M01_L79
       mov       r8d,ecx
       shl       r8,4
       mov       [rbp-44],edi
       cmp       [rdx+r8+10],edi
       jne       near ptr M01_L64
       cmp       ecx,[rsi+8]
       jae       near ptr M01_L79
       mov       [rbp-48],ecx
       mov       edx,ecx
       shl       rdx,4
       mov       rsi,[rsi+rdx+18]
       mov       rdi,rsi
       lea       rsi,[rbp-40]
       call      00007BC8F4A761F0
       mov       rcx,[rbp-110]
       cmp       rax,rcx
       jne       near ptr M01_L67
       mov       eax,[rbp-48]
M01_L08:
       mov       rdx,[rbp-40]
       cmp       eax,0FFFFFFFF
       setne     sil
       movzx     esi,sil
       xor       edi,edi
       mov       [rbp-40],rdi
       test      esi,esi
       je        near ptr M01_L70
       mov       rax,rdx
M01_L09:
       mov       [rbp-0E8],rax
       mov       rdi,[rax+8]
       mov       [rbp-0F0],rdi
       xor       edi,edi
       mov       [rbp-34],edi
       cmp       qword ptr [rbp-0F0],0
       je        near ptr M01_L23
       mov       rdi,[rbp-0F0]
       call      00007BC8F48EC520
       test      eax,eax
       je        near ptr M01_L24
M01_L10:
       mov       dword ptr [rbp-34],1
       mov       rax,[rbp-0E8]
       mov       rcx,[rax+10]
       mov       [rbp-120],rcx
       cmp       [rcx],cl
       cmp       qword ptr [rcx+8],0
       je        near ptr M01_L28
       mov       rdx,[rcx+18]
       mov       [rbp-130],rdx
       mov       r8,[rdx]
       mov       [rbp-98],r8
       mov       rdi,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       r8,rdi
       jne       near ptr M01_L18
       lea       rdi,[rbx+0C]
       mov       [rbp-58],rdi
       mov       edi,15051505
       mov       esi,15051505
       mov       r11,[rbp-58]
       mov       r9d,[rbp-0A4]
       mov       r10d,r9d
       cmp       r10d,2
       jle       short M01_L12
M01_L11:
       add       r10d,0FFFFFFFC
       mov       eax,edi
       rol       eax,5
       add       edi,eax
       xor       edi,[r11]
       mov       eax,esi
       rol       eax,5
       add       esi,eax
       xor       esi,[r11+4]
       add       r11,8
       cmp       r10d,2
       jg        short M01_L11
M01_L12:
       test      r10d,r10d
       jle       short M01_L13
       mov       eax,esi
       rol       eax,5
       add       eax,esi
       mov       esi,eax
       xor       esi,[r11]
M01_L13:
       imul      eax,esi,5D588B65
       add       eax,edi
       xor       edi,edi
       mov       [rbp-58],rdi
M01_L14:
       mov       [rbp-4C],eax
       mov       rcx,[rbp-120]
       mov       rsi,[rcx+8]
       mov       edi,eax
       imul      rdi,[rcx+30]
       shr       rdi,20
       inc       rdi
       mov       r10d,[rsi+8]
       mov       r11d,r10d
       imul      rdi,r11
       shr       rdi,20
       cmp       edi,r10d
       jae       near ptr M01_L26
       mov       edi,edi
       lea       rsi,[rsi+rdi*4+10]
       mov       esi,[rsi]
       mov       rcx,[rcx+10]
       mov       [rbp-138],rcx
       xor       r10d,r10d
       mov       [rbp-50],r10d
       dec       esi
       mov       r11d,[rcx+8]
       mov       [rbp-0A0],r11d
       cmp       r11d,esi
       jbe       near ptr M01_L28
M01_L15:
       mov       esi,esi
       lea       rsi,[rsi+rsi*2]
       lea       rdi,[rcx+rsi*8+10]
       mov       [rbp-128],rdi
       cmp       [rdi+10],eax
       jne       near ptr M01_L22
       mov       rsi,[rdi]
       mov       r10,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp-98],r10
       jne       near ptr M01_L21
       cmp       rsi,rbx
       jne       short M01_L19
       mov       esi,1
M01_L16:
       test      esi,esi
       mov       rdi,[rbp-128]
       je        near ptr M01_L22
       add       rdi,8
M01_L17:
       test      rdi,rdi
       je        near ptr M01_L29
       mov       r12,[rdi]
       jmp       near ptr M01_L31
M01_L18:
       mov       rdi,rdx
       mov       rsi,rbx
       mov       r11,7BC875650708
       call      qword ptr [r11]
       mov       rdx,[rbp-130]
       jmp       near ptr M01_L14
M01_L19:
       test      rsi,rsi
       je        short M01_L20
       mov       r9d,[rbp-0A4]
       cmp       [rsi+8],r9d
       jne       short M01_L20
       lea       r10,[rsi+0C]
       mov       esi,[rsi+8]
       add       esi,esi
       mov       edx,esi
       lea       rsi,[rbx+0C]
       mov       rdi,r10
       call      qword ptr [7BC876517A68]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       esi,eax
       mov       rdx,[rbp-130]
       jmp       short M01_L16
M01_L20:
       xor       esi,esi
       jmp       short M01_L16
M01_L21:
       mov       rdi,rdx
       mov       rdx,rbx
       mov       r11,7BC875650710
       call      qword ptr [r11]
       mov       esi,eax
       mov       rdx,[rbp-130]
       jmp       near ptr M01_L16
M01_L22:
       mov       esi,[rdi+14]
       mov       r10d,[rbp-50]
       inc       r10d
       mov       r11d,[rbp-0A0]
       cmp       r11d,r10d
       jae       short M01_L25
       call      qword ptr [7BC87651F1F8]
       int       3
M01_L23:
       xor       edi,edi
       call      qword ptr [7BC8775B7FC0]
       int       3
M01_L24:
       mov       rdi,[rbp-0F0]
       call      qword ptr [7BC8775B5188]; System.Threading.Monitor.Enter_Slowpath(System.Object)
       jmp       near ptr M01_L10
M01_L25:
       cmp       r11d,esi
       mov       [rbp-50],r10d
       mov       eax,[rbp-4C]
       mov       rcx,[rbp-138]
       jbe       short M01_L28
       jmp       near ptr M01_L15
M01_L26:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L27:
       jmp       short M01_L30
M01_L28:
       xor       edi,edi
       jmp       near ptr M01_L17
M01_L29:
       mov       rdi,[r12+18]
       mov       rdi,[rdi]
       call      System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [7BC8770A7810]; Digitemal.DynamicComparer.Internal.PropertyPathResolver.Resolve(System.Type, System.String)
       mov       r12,rax
       mov       rax,[rbp-0E8]
       mov       rdi,[rax+10]
       mov       ecx,[rdi+38]
       sub       ecx,[rdi+40]
       cmp       ecx,80
       jl        short M01_L27
       mov       rdi,[rax+10]
       cmp       [rdi],edi
       call      qword ptr [7BC87655A710]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Clear()
M01_L30:
       mov       rdi,[rbp-0E8]
       mov       rdi,[rdi+10]
       cmp       [rdi],dil
       mov       rsi,rbx
       mov       rdx,r12
       mov       ecx,2
       call      qword ptr [7BC876516688]; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryInsert(System.__Canon, System.__Canon, System.Collections.Generic.InsertionBehavior)
       nop
M01_L31:
       mov       rdi,[rbp-0F0]
       call      00007BC8F48ECCF0
       test      eax,eax
       jne       near ptr M01_L71
M01_L32:
       mov       r12,[r12+10]
       mov       rdi,r15
       call      System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdi,[rax+10]
       test      rdi,rdi
       je        short M01_L33
       mov       rcx,[rdi]
       test      rcx,rcx
       je        short M01_L33
       mov       rax,rcx
       jmp       short M01_L34
M01_L33:
       mov       rdi,rax
       call      qword ptr [7BC8768FCA08]; System.RuntimeType.InitializeCache()
M01_L34:
       cmp       [rax],al
       mov       [rbp-160],rax
       lea       rcx,[rax+40]
       mov       [rbp-168],rcx
       mov       rdx,[rcx]
       test      rdx,rdx
       jne       short M01_L35
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache+MemberInfoCache<System.Reflection.RuntimeMethodInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-178],rax
       lea       rdi,[rax+10]
       mov       rsi,[rbp-160]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-168]
       mov       rsi,[rbp-178]
       xor       edx,edx
       call      00007BC8F4A846A0
       mov       rdi,rax
       test      rdi,rdi
       cmove     rdi,[rbp-178]
       mov       rdx,rdi
M01_L35:
       cmp       [rdx],dl
       mov       [rbp-170],rdx
       lea       rdi,[rdx+20]
       mov       rsi,offset MT_System.Reflection.CerHashtable<System.String, System.Reflection.RuntimeMethodInfo[]>
       mov       rdx,7BC8F0807A30
       call      qword ptr [7BC8768FCE28]; System.Reflection.CerHashtable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].get_Item(System.__Canon)
       test      rax,rax
       jne       short M01_L36
       mov       rdi,[rbp-170]
       mov       rsi,7BC8F0807A30
       mov       edx,1
       xor       ecx,ecx
       call      qword ptr [7BC8768FCE40]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
M01_L36:
       mov       [rbp-150],rax
       mov       ecx,[rax+8]
       mov       [rbp-9C],ecx
       mov       esi,ecx
       xor       edi,edi
       mov       [rbp-88],rdi
       mov       [rbp-80],rdi
       mov       [rbp-78],edi
       mov       [rbp-74],esi
       xor       edx,edx
M01_L37:
       cmp       ecx,edx
       jle       short M01_L40
       cmp       edx,ecx
       jae       near ptr M01_L79
       mov       [rbp-0B0],rdx
       mov       r8,[rax+rdx*8+10]
       mov       [rbp-158],r8
       mov       esi,[r8+58]
       mov       edi,esi
       and       edi,2A
       cmp       edi,esi
       jne       short M01_L39
       cmp       dword ptr [rbp-78],0
       jne       near ptr M01_L72
       mov       [rbp-80],r8
M01_L38:
       mov       edi,[rbp-78]
       inc       edi
       mov       [rbp-78],edi
M01_L39:
       mov       rdx,[rbp-0B0]
       inc       edx
       mov       rdi,rdx
       mov       rax,[rbp-150]
       mov       ecx,[rbp-9C]
       jmp       short M01_L37
M01_L40:
       vmovdqu   xmm0,xmmword ptr [rbp-88]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdi,[rbp-78]
       mov       [rbp-60],rdi
       cmp       dword ptr [rbp-60],0
       je        near ptr M01_L52
       cmp       qword ptr [rbp-70],0
       jne       short M01_L42
       mov       rax,[rbp-68]
M01_L41:
       mov       rcx,rax
       mov       [rbp-148],rcx
       cmp       dword ptr [rbp-60],1
       jne       short M01_L43
       mov       [rbp-140],rax
       jmp       near ptr M01_L53
M01_L42:
       mov       rax,[rbp-70]
       cmp       dword ptr [rax+8],0
       jbe       near ptr M01_L79
       mov       rdi,[rbp-70]
       mov       rax,[rdi+10]
       jmp       short M01_L41
M01_L43:
       mov       eax,1
       cmp       dword ptr [rbp-60],1
       jle       short M01_L46
M01_L44:
       cmp       qword ptr [rbp-70],0
       jne       near ptr M01_L48
       mov       rdi,[rbp-68]
       mov       [rbp-0B8],rax
M01_L45:
       mov       rsi,rcx
       call      qword ptr [7BC8775BC5B8]
       test      eax,eax
       je        near ptr M01_L77
       mov       rdi,[rbp-0B8]
       inc       edi
       cmp       edi,[rbp-60]
       mov       rax,rdi
       mov       rcx,[rbp-148]
       jl        short M01_L44
M01_L46:
       cmp       dword ptr [rbp-60],0
       je        near ptr M01_L50
       cmp       dword ptr [rbp-60],1
       jne       short M01_L49
       mov       rdi,offset MT_System.Reflection.MethodInfo[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rdi,rax
       mov       [rbp-180],rdi
       mov       rdx,[rbp-68]
       xor       esi,esi
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rdi,[rbp-180]
M01_L47:
       mov       esi,[rbp-60]
       call      qword ptr [7BC8775BC5E8]
       mov       rsi,rax
       mov       rdi,offset MT_System.Reflection.MethodInfo
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-140],rax
       jmp       short M01_L53
M01_L48:
       mov       rdi,[rbp-70]
       cmp       eax,[rdi+8]
       jae       near ptr M01_L79
       mov       rdi,[rbp-70]
       mov       [rbp-0B8],rax
       mov       rdi,[rdi+rax*8+10]
       jmp       near ptr M01_L45
M01_L49:
       lea       rsi,[rbp-70]
       mov       edx,[rbp-60]
       mov       rdi,7BC8775E8540
       call      qword ptr [7BC876E97528]; System.Array.Resize[[System.__Canon, System.Private.CoreLib]](System.__Canon[] ByRef, Int32)
       mov       edi,[rbp-60]
       mov       [rbp-5C],edi
       mov       rdi,[rbp-70]
       jmp       short M01_L47
M01_L50:
       test      byte ptr [7BC8775E8BF8],1
       je        near ptr M01_L78
M01_L51:
       mov       rdi,7BA915001840
       mov       rdi,[rdi]
       jmp       near ptr M01_L47
M01_L52:
       xor       eax,eax
       mov       [rbp-140],rax
M01_L53:
       mov       rdi,offset MT_System.Type[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-0C8],rax
       lea       rdi,[rax+10]
       mov       rsi,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Reflection.RuntimeMethodInfo
       mov       r12,[rbp-140]
       cmp       [r12],rdi
       jne       near ptr M01_L57
       mov       rdi,r12
       mov       rsi,[rbp-0C8]
       cmp       [rdi],edi
       call      qword ptr [7BC8769652A0]; System.Reflection.RuntimeMethodInfo.MakeGenericMethod(System.Type[])
       mov       r12,rax
M01_L54:
       mov       rdi,offset MT_System.Object[]
       mov       esi,3
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-0D0],rax
       lea       rdi,[rax+10]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_Digitemal.DynamicComparer.NullOrdering
       call      CORINFO_HELP_NEWSFAST
       mov       [rax+8],r14d
       mov       rbx,[rbp-0D0]
       lea       rdi,[rbx+18]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Boolean
       call      CORINFO_HELP_NEWSFAST
       mov       [rax+8],r13b
       lea       rdi,[rbx+20]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [r12],rdi
       jne       short M01_L58
       mov       rdi,r12
       mov       r8,rbx
       xor       esi,esi
       xor       edx,edx
       xor       ecx,ecx
       xor       r9d,r9d
       call      qword ptr [7BC876965258]; System.Reflection.RuntimeMethodInfo.Invoke(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
M01_L55:
       mov       rcx,rax
       test      rcx,rcx
       je        short M01_L56
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M01_L56
       mov       rsi,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rax
M01_L56:
       mov       rax,rcx
       jmp       short M01_L59
M01_L57:
       mov       rdi,r12
       mov       rsi,[rbp-0C8]
       mov       rax,[r12]
       mov       rax,[rax+60]
       call      qword ptr [rax+38]
       mov       r12,rax
       jmp       near ptr M01_L54
M01_L58:
       mov       rdi,r12
       mov       r8,rbx
       xor       esi,esi
       xor       edx,edx
       xor       ecx,ecx
       xor       r9d,r9d
       mov       rax,[r12]
       mov       rax,[rax+58]
       call      qword ptr [rax+30]
       jmp       short M01_L55
M01_L59:
       add       rsp,158
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L60:
       mov       rdi,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       edi,1DF
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7BC8770A7720]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L61:
       add       rdi,2
       jmp       near ptr M01_L01
M01_L62:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       edi,3C1
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       r15,rax
       mov       edi,32B
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,rbx
       call      qword ptr [7BC876E9E190]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L63:
       mov       rdi,offset MT_System.Runtime.CompilerServices.ConditionalWeakTable<System.Type, Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache>+CreateValueCallback
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,rax
       mov       [rbp-0F8],rcx
       mov       rsi,7BA9150009D0
       mov       rsi,[rsi]
       mov       rdi,rcx
       mov       rdx,offset Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c.<GetResolved>b__8_0(System.Type)
       call      qword ptr [7BC876516E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,7BA9150009D8
       mov       rsi,[rbp-0F8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-0F8]
       mov       rax,rcx
       mov       rcx,rax
       jmp       near ptr M01_L03
M01_L64:
       mov       [rbp-48],ecx
       mov       rcx,[rbp-110]
       jmp       short M01_L67
M01_L65:
       mov       rcx,[rbp-110]
       jmp       short M01_L69
M01_L66:
       mov       rcx,[rbp-110]
       jmp       short M01_L69
M01_L67:
       mov       rsi,[rbp-118]
       mov       rdi,[rsi+18]
       mov       eax,[rbp-48]
       cmp       eax,[rdi+8]
       jae       near ptr M01_L79
       shl       rax,4
       mov       eax,[rdi+rax+14]
       cmp       eax,0FFFFFFFF
       jne       short M01_L68
       mov       rax,rsi
       jmp       short M01_L69
M01_L68:
       mov       ecx,eax
       mov       rax,rsi
       mov       edi,[rbp-44]
       jmp       near ptr M01_L07
M01_L69:
       xor       esi,esi
       mov       [rbp-40],rsi
       mov       eax,0FFFFFFFF
       jmp       near ptr M01_L08
M01_L70:
       mov       rsi,rcx
       mov       rax,[rbp-100]
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       rdx,rax
       mov       rsi,[rbp-110]
       mov       rdi,[rbp-108]
       call      qword ptr [7BC8770A7990]; System.Runtime.CompilerServices.ConditionalWeakTable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAddLocked(System.__Canon, System.__Canon)
       jmp       near ptr M01_L09
M01_L71:
       mov       edi,eax
       mov       rsi,[rbp-0F0]
       call      qword ptr [7BC8775BC0F0]
       jmp       near ptr M01_L32
M01_L72:
       cmp       dword ptr [rbp-78],1
       jne       short M01_L75
       cmp       dword ptr [rbp-74],2
       jge       short M01_L74
       mov       dword ptr [rbp-74],4
M01_L73:
       movsxd    rsi,dword ptr [rbp-74]
       mov       rdi,offset MT_System.Reflection.MethodInfo[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-88],rax
       mov       rdi,[rbp-88]
       mov       rdx,[rbp-80]
       xor       esi,esi
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       jmp       short M01_L76
M01_L74:
       jmp       short M01_L73
M01_L75:
       mov       esi,[rbp-74]
       cmp       esi,[rbp-78]
       jne       short M01_L76
       mov       r9d,[rbp-74]
       add       r9d,r9d
       mov       [rbp-8C],r9d
       lea       rsi,[rbp-88]
       mov       edx,r9d
       mov       rdi,7BC8775E8540
       call      qword ptr [7BC876E97528]; System.Array.Resize[[System.__Canon, System.Private.CoreLib]](System.__Canon[] ByRef, Int32)
       mov       esi,[rbp-8C]
       mov       [rbp-74],esi
M01_L76:
       movsxd    rsi,dword ptr [rbp-78]
       mov       rdi,[rbp-88]
       mov       rdx,[rbp-158]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       jmp       near ptr M01_L38
M01_L77:
       mov       rdi,[rbp-148]
       call      qword ptr [7BC8775BC5D0]
       mov       rdi,rax
       call      CORINFO_HELP_THROW
       int       3
M01_L78:
       mov       rdi,offset MT_System.Array+EmptyArray<System.Reflection.MethodInfo>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L51
M01_L79:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       push      rax
       test      rdi,rdi
       jne       short M01_L81
M01_L80:
       xor       edi,edi
       jmp       short M01_L82
M01_L81:
       mov       rax,offset MT_System.Reflection.TargetInvocationException
       cmp       [rdi],rax
       jne       short M01_L80
M01_L82:
       test      rdi,rdi
       jne       short M01_L83
       xor       eax,eax
       jmp       short M01_L84
M01_L83:
       mov       [rbp-0C0],rdi
       mov       rdi,[rbp-0C0]
       cmp       [rdi],edi
       call      qword ptr [7BC876517A08]
       test      rax,rax
       setne     al
       movzx     eax,al
M01_L84:
       add       rsp,8
       ret
       push      rax
       mov       rdi,[rbp-0C0]
       cmp       [rdi],edi
       call      qword ptr [7BC876517A08]
       mov       rdi,rax
       call      qword ptr [7BC8770A7750]
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7BC8770A7768]
       call      CORINFO_HELP_RETHROW
       int       3
       push      rax
       cmp       dword ptr [rbp-34],0
       je        short M01_L86
       cmp       qword ptr [rbp-0F0],0
       jne       short M01_L85
       xor       edi,edi
       call      qword ptr [7BC8775B7FC0]
       int       3
M01_L85:
       mov       rdi,[rbp-0F0]
       call      00007BC8F48ECCF0
       test      eax,eax
       je        short M01_L86
       mov       edi,eax
       mov       rsi,[rbp-0F0]
       call      qword ptr [7BC8775BC0F0]
M01_L86:
       nop
       add       rsp,8
       ret
; Total bytes of code 3264
```
```assembly
; System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       push      rbp
       mov       rbp,rsp
       test      dil,2
       jne       short M02_L01
       mov       rax,[rdi+20]
       add       rax,10
       mov       rax,[rax]
M02_L00:
       test      rax,rax
       je        short M02_L02
       pop       rbp
       ret
M02_L01:
       mov       rax,rdi
       and       rax,0FFFFFFFFFFFFFFFD
       add       rax,8
       mov       rax,[rax]
       jmp       short M02_L00
M02_L02:
       pop       rbp
       jmp       qword ptr [7BC876515C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
; Total bytes of code 51
```
```assembly
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0B0]
       mov       rdx,rsi
       mov       [rbp-8C],rdx
       mov       rsi,rdi
       mov       [rbp-94],rsi
       xor       edi,edi
       mov       [rbp-9C],rdi
       mov       ecx,0FFFFFFFF
       mov       [rbp-84],ecx
       xor       r8d,r8d
       mov       [rbp-0A4],r8
       lea       rdi,[rbp-80]
       call      qword ptr [7BC87615D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdx,[rbp-8C]
       mov       rsi,[rbp-94]
       mov       rdi,[rbp-9C]
       mov       ecx,[rbp-84]
       mov       r8,[rbp-0A4]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rdi,[rbp-80]
       call      qword ptr [7BC87615D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       add       rsp,88
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 162
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       mov       rbp,rsp
       cmp       rdx,8
       jb        near ptr M04_L05
       cmp       rdi,rsi
       je        near ptr M04_L04
       cmp       rdx,10
       jae       short M04_L00
       add       rdx,0FFFFFFFFFFFFFFF8
       mov       rax,[rdi]
       sub       rax,[rsi]
       mov       rdi,[rdi+rdx]
       sub       rdi,[rsi+rdx]
       or        rax,rdi
       sete      al
       movzx     eax,al
       jmp       near ptr M04_L09
M04_L00:
       xor       eax,eax
       add       rdx,0FFFFFFFFFFFFFFF0
       je        short M04_L03
       movups    xmm0,[rdi]
       movups    xmm1,[rsi]
       pcmpeqb   xmm0,xmm1
       pmovmskb  ecx,xmm0
       cmp       ecx,0FFFF
       jne       short M04_L02
M04_L01:
       add       rax,10
       cmp       rdx,rax
       jbe       short M04_L03
       movups    xmm0,[rdi+rax]
       movups    xmm1,[rsi+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  ecx,xmm0
       cmp       ecx,0FFFF
       je        short M04_L01
M04_L02:
       xor       eax,eax
       pop       rbp
       ret
M04_L03:
       movups    xmm0,[rdi+rdx]
       movups    xmm1,[rsi+rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M04_L02
M04_L04:
       mov       eax,1
       pop       rbp
       ret
M04_L05:
       cmp       rdx,4
       jb        short M04_L06
       add       rdx,0FFFFFFFFFFFFFFFC
       mov       eax,[rdi]
       sub       eax,[rsi]
       mov       edi,[rdi+rdx]
       sub       edi,[rsi+rdx]
       or        eax,edi
       sete      al
       movzx     eax,al
       jmp       short M04_L09
M04_L06:
       xor       eax,eax
       mov       rcx,rdx
       and       rcx,2
       je        short M04_L07
       movzx     eax,word ptr [rdi]
       movzx     r8d,word ptr [rsi]
       sub       eax,r8d
M04_L07:
       test      dl,1
       je        short M04_L08
       movzx     edx,byte ptr [rdi+rcx]
       movzx     ecx,byte ptr [rsi+rcx]
       sub       edx,ecx
       or        eax,edx
M04_L08:
       test      eax,eax
       sete      al
       movzx     eax,al
M04_L09:
       pop       rbp
       ret
; Total bytes of code 236
```
```assembly
; System.Threading.Monitor.Enter_Slowpath(System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,68
       lea       rbp,[rsp+90]
       mov       [rbp-30],rdi
       lea       rdi,[rbp-30]
       mov       [rbp-90],rdi
       lea       rdi,[rbp-88]
       call      qword ptr [7BC87615D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-90]
       call      qword ptr [rax]
       lea       rdi,[rbp-88]
       call      qword ptr [7BC87615D128]; CORINFO_HELP_JIT_PINVOKE_END
       nop
       add       rsp,68
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 95
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver.Resolve(System.Type, System.String)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-170],xmm8
       mov       rax,0FFFFFFFFFFFFFEE0
M06_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm8
       vmovdqa   xmmword ptr [rbp+rax-30],xmm8
       vmovdqa   xmmword ptr [rbp+rax-20],xmm8
       add       rax,30
       jne       short M06_L00
       mov       [rbp-40],rax
       mov       [rbp-30],rdi
       mov       [rbp-38],rsi
       mov       dword ptr [rbp-130],3E8
       mov       rdi,[rbp-38]
       mov       esi,2E
       xor       edx,edx
       cmp       [rdi],edi
       call      qword ptr [7BC8770A7D20]; System.String.Split(Char, System.StringSplitOptions)
       mov       [rbp-90],rax
       mov       rax,7BA9150009E8
       mov       rax,[rax]
       mov       [rbp-98],rax
       mov       rax,[rbp-90]
       mov       [rbp-0A0],rax
       mov       rax,[rbp-90]
       mov       [rbp-0A8],rax
       mov       rax,[rbp-98]
       mov       [rbp-0B0],rax
       cmp       qword ptr [rbp-98],0
       jne       short M06_L01
       mov       rdi,7BC8770D8FF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,offset MT_System.Func<System.String, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-118],rax
       mov       rdi,[rbp-118]
       xor       esi,esi
       mov       rdx,offset System.String.IsNullOrWhiteSpace(System.String)
       mov       rcx,7BC87564D140
       call      qword ptr [7BC8765172B8]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rsi,[rbp-118]
       mov       rdi,7BA9150009E8
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-118]
       mov       [rbp-0B0],rax
M06_L01:
       mov       rax,[rbp-0A0]
       mov       [rbp-0B8],rax
       mov       rdx,[rbp-0B0]
       mov       rsi,[rbp-0A8]
       mov       rdi,7BC8770D7DC0
       call      qword ptr [7BC8770A7AC8]; System.Linq.Enumerable.Any[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       test      eax,eax
       je        near ptr M06_L02
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-110],rax
       mov       edi,28F
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-138],rax
       mov       edi,459
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-140],rax
       mov       rdi,[rbp-138]
       mov       rdx,[rbp-140]
       mov       rsi,[rbp-38]
       call      qword ptr [7BC876E9C8D0]; System.String.Concat(System.String, System.String, System.String)
       mov       [rbp-148],rax
       mov       edi,32B
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-150],rax
       mov       rsi,[rbp-148]
       mov       rdx,[rbp-150]
       mov       rdi,[rbp-110]
       call      qword ptr [7BC876E9E190]
       mov       rdi,[rbp-110]
       call      CORINFO_HELP_THROW
       int       3
M06_L02:
       mov       rdi,offset MT_System.Collections.Generic.List<System.Func<System.Object, System.Object>>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C0],rax
       mov       rdi,[rbp-0C0]
       call      qword ptr [7BC876E9E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-0C0]
       mov       [rbp-40],rax
       mov       rdi,offset MT_System.Collections.Generic.List<System.Reflection.PropertyInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C8],rax
       mov       rdi,[rbp-0C8]
       call      qword ptr [7BC876E9E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-0C8]
       mov       [rbp-48],rax
       mov       rax,[rbp-30]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-58],rax
       mov       rax,[rbp-0B8]
       mov       [rbp-60],rax
       xor       eax,eax
       mov       [rbp-64],eax
       jmp       near ptr M06_L06
M06_L03:
       mov       rax,[rbp-60]
       mov       ecx,[rbp-64]
       cmp       ecx,[rax+8]
       jae       near ptr M06_L08
       mov       edx,ecx
       lea       rax,[rax+rdx*8+10]
       mov       rax,[rax]
       mov       [rbp-70],rax
       mov       rdi,[rbp-50]
       mov       rsi,[rbp-70]
       mov       rdx,[rbp-38]
       call      qword ptr [7BC8770A7D38]; Digitemal.DynamicComparer.Internal.PropertyPathResolver.ResolveProperty(System.Type, System.String, System.String)
       mov       [rbp-78],rax
       mov       rdi,[rbp-48]
       mov       rsi,[rbp-78]
       cmp       [rdi],edi
       call      qword ptr [7BC8766069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       mov       rdi,7BC8F0802050
       mov       rsi,7BC8F0807AD8
       call      qword ptr [7BC8770A7D50]; System.Linq.Expressions.Expression.Parameter(System.Type, System.String)
       mov       [rbp-80],rax
       mov       rax,[rbp-78]
       mov       [rbp-120],rax
       mov       rdi,[rbp-120]
       mov       rsi,7BC8770D9000
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-120]
       mov       rax,[rbp-120]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       [rbp-0D0],rax
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D0]
       mov       [rbp-0E0],rax
       cmp       qword ptr [rbp-0D0],0
       jne       short M06_L04
       mov       rdi,7BC8770D9108
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0E0],rax
M06_L04:
       mov       rdi,[rbp-0D8]
       mov       rsi,[rbp-0E0]
       call      qword ptr [7BC8770A7D68]; System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression, System.Type)
       mov       [rbp-158],rax
       mov       rdi,[rbp-158]
       mov       rsi,[rbp-78]
       call      qword ptr [7BC8770A7D80]; System.Linq.Expressions.Expression.Property(System.Linq.Expressions.Expression, System.Reflection.PropertyInfo)
       mov       [rbp-160],rax
       mov       rdi,[rbp-160]
       mov       rsi,7BC8F0802050
       call      qword ptr [7BC8770A7D68]; System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression, System.Type)
       mov       [rbp-88],rax
       mov       rdi,offset MT_System.Linq.Expressions.ParameterExpression[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-0E8],rax
       mov       rdi,[rbp-0E8]
       mov       rdx,[rbp-80]
       xor       esi,esi
       call      qword ptr [7BC8765157A0]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rdx,[rbp-0E8]
       mov       rsi,[rbp-88]
       mov       rdi,7BC8770D81F0
       call      qword ptr [7BC8770A7B40]; System.Linq.Expressions.Expression.Lambda[[System.__Canon, System.Private.CoreLib]](System.Linq.Expressions.Expression, System.Linq.Expressions.ParameterExpression[])
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7BC8770A7D98]; System.Linq.Expressions.Expression`1[[System.__Canon, System.Private.CoreLib]].Compile()
       mov       [rbp-168],rax
       mov       rsi,[rbp-168]
       mov       rdi,[rbp-40]
       cmp       [rdi],edi
       call      qword ptr [7BC8766069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       mov       rax,[rbp-78]
       mov       [rbp-128],rax
       mov       rdi,[rbp-128]
       mov       rsi,7BC8770D9110
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-128]
       mov       rax,[rbp-128]
       mov       rax,[rax]
       mov       rax,[rax+50]
       call      qword ptr [rax+10]
       mov       [rbp-58],rax
       mov       rdi,[rbp-58]
       call      qword ptr [7BC8770A7690]; System.Nullable.GetUnderlyingType(System.Type)
       mov       [rbp-0F0],rax
       mov       rax,[rbp-0F0]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F0],0
       jne       short M06_L05
       mov       rdi,7BC8770D9218
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-0F8],rax
M06_L05:
       mov       rdi,7BC8770D921C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0F8]
       mov       [rbp-50],rax
       mov       eax,[rbp-64]
       inc       eax
       mov       [rbp-64],eax
M06_L06:
       mov       eax,[rbp-130]
       dec       eax
       mov       [rbp-130],eax
       cmp       dword ptr [rbp-130],0
       jg        short M06_L07
       lea       rdi,[rbp-130]
       mov       esi,0F3
       call      CORINFO_HELP_PATCHPOINT
M06_L07:
       mov       rax,[rbp-60]
       mov       eax,[rax+8]
       cmp       eax,[rbp-64]
       jg        near ptr M06_L03
       mov       rdi,7BC8770D9220
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,[rbp-40]
       cmp       [rdi],edi
       call      qword ptr [7BC876E9E898]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].ToArray()
       mov       [rbp-100],rax
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-108],rax
       mov       rdi,[rbp-48]
       cmp       [rdi],edi
       call      qword ptr [7BC876E9E898]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].ToArray()
       mov       [rbp-170],rax
       mov       rcx,[rbp-170]
       mov       rsi,[rbp-100]
       mov       rdx,[rbp-58]
       mov       rdi,[rbp-108]
       call      qword ptr [7BC8770A7DB0]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath..ctor(System.Func`2<System.Object,System.Object>[], System.Type, System.Reflection.PropertyInfo[])
       mov       rax,[rbp-108]
       add       rsp,170
       pop       rbp
       ret
M06_L08:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1412
```
```assembly
; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryInsert(System.__Canon, System.__Canon, System.Collections.Generic.InsertionBehavior)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+70]
       mov       [rbp-30],rdi
       mov       rbx,rdi
       mov       r15,rsi
       mov       r14,rdx
       mov       r13d,ecx
       test      r15,r15
       je        near ptr M07_L09
       cmp       qword ptr [rbx+8],0
       jne       short M07_L00
       mov       rdi,rbx
       xor       esi,esi
       call      qword ptr [7BC87617ED58]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
M07_L00:
       mov       r12,[rbx+10]
       mov       rax,[rbx+18]
       mov       [rbp-58],rax
       mov       rdi,[rbx]
       call      qword ptr [7BC876161110]
       mov       rdi,[rbp-58]
       mov       r11,rax
       mov       rsi,r15
       call      qword ptr [rax]
       mov       [rbp-34],eax
       xor       ecx,ecx
       mov       [rbp-38],ecx
       mov       rdi,[rbx+8]
       mov       edx,eax
       imul      rdx,[rbx+30]
       shr       rdx,20
       inc       rdx
       mov       esi,[rdi+8]
       mov       r8d,esi
       imul      rdx,r8
       shr       rdx,20
       cmp       edx,esi
       jae       near ptr M07_L12
       mov       edx,edx
       lea       rdx,[rdi+rdx*4+10]
       mov       [rbp-60],rdx
       mov       esi,[rdx]
       dec       esi
       mov       r8d,[r12+8]
       mov       [rbp-4C],r8d
       cmp       r8d,esi
       ja        short M07_L03
       mov       r8d,[rbp-4C]
M07_L01:
       mov       r13d,[rbx+40]
       test      r13d,r13d
       jle       near ptr M07_L06
       mov       edi,[rbx+3C]
       mov       r9d,edi
       cmp       edi,r8d
       jae       near ptr M07_L12
       lea       rdi,[rdi+rdi*2]
       mov       edi,[r12+rdi*8+24]
       neg       edi
       add       edi,0FFFFFFFD
       mov       [rbx+3C],edi
       dec       r13d
       mov       [rbx+40],r13d
       jmp       near ptr M07_L08
M07_L02:
       mov       r9,[rbp-68]
       mov       esi,[r9+14]
       mov       ecx,[rbp-38]
       inc       ecx
       mov       r8d,[rbp-4C]
       mov       [rbp-38],ecx
       cmp       r8d,ecx
       jb        near ptr M07_L11
       cmp       r8d,esi
       jbe       short M07_L01
       mov       eax,[rbp-34]
M07_L03:
       mov       edi,esi
       lea       rsi,[rdi+rdi*2]
       mov       [rbp-48],rsi
       lea       r9,[r12+rsi*8+10]
       mov       [rbp-68],r9
       cmp       [r9+10],eax
       jne       short M07_L02
       mov       rdi,[rbx]
       call      qword ptr [7BC876161000]
       mov       rsi,[rbp-48]
       mov       rsi,[r12+rsi*8+10]
       mov       rdi,[rbp-58]
       mov       r11,rax
       mov       rdx,r15
       call      qword ptr [rax]
       test      eax,eax
       je        short M07_L02
       cmp       r13b,1
       je        short M07_L04
       cmp       r13b,2
       je        near ptr M07_L10
       xor       eax,eax
       add       rsp,48
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M07_L04:
       mov       r9,[rbp-68]
       lea       rdi,[r9+8]
       mov       rsi,r14
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
M07_L05:
       mov       eax,1
       add       rsp,48
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M07_L06:
       mov       edi,[rbx+38]
       mov       r13d,edi
       cmp       r8d,r13d
       jne       short M07_L07
       call      qword ptr [7BC8761798B8]; Precode of System.Collections.HashHelpers.ExpandPrime(Int32)
       mov       esi,eax
       mov       rdi,rbx
       xor       edx,edx
       call      qword ptr [7BC87617ED78]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
       mov       rdi,[rbx+8]
       mov       r12d,[rbp-34]
       mov       esi,r12d
       imul      rsi,[rbx+30]
       shr       rsi,20
       inc       rsi
       mov       eax,[rdi+8]
       mov       ecx,eax
       imul      rsi,rcx
       shr       rsi,20
       cmp       esi,eax
       jae       near ptr M07_L12
       mov       esi,esi
       lea       rdx,[rdi+rsi*4+10]
       mov       rax,rdx
       mov       [rbp-60],rax
M07_L07:
       lea       edi,[r13+1]
       mov       [rbx+38],edi
       mov       r12,[rbx+10]
       mov       r9d,r13d
M07_L08:
       cmp       r9d,[r12+8]
       jae       near ptr M07_L12
       mov       [rbp-3C],r9d
       mov       edi,r9d
       lea       rdi,[rdi+rdi*2]
       lea       r13,[r12+rdi*8+10]
       mov       eax,[rbp-34]
       mov       [r13+10],eax
       mov       rdx,[rbp-60]
       mov       edi,[rdx]
       dec       edi
       mov       [r13+14],edi
       mov       rdi,r13
       mov       rsi,r15
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       lea       rdi,[r13+8]
       mov       rsi,r14
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rbp-3C]
       inc       r13d
       mov       r15,[rbp-60]
       mov       [r15],r13d
       inc       dword ptr [rbx+44]
       cmp       dword ptr [rbp-38],64
       jbe       near ptr M07_L05
       mov       rdi,[rbp-58]
       call      qword ptr [7BC876169808]
       test      rax,rax
       je        near ptr M07_L05
       mov       esi,[r12+8]
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [7BC87617ED78]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
       jmp       near ptr M07_L05
M07_L09:
       mov       edi,4
       call      qword ptr [7BC876170A40]
       int       3
M07_L10:
       mov       rdi,[rbx]
       call      qword ptr [7BC876160878]
       mov       rdi,rax
       mov       rsi,r15
       call      qword ptr [7BC876182F68]
       int       3
M07_L11:
       call      qword ptr [7BC876170B58]
       int       3
M07_L12:
       call      qword ptr [7BC87615D0C8]
       int       3
; Total bytes of code 690
```
```assembly
; System.RuntimeType.InitializeCache()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rax
       mov       rbx,rdi
       lea       rdi,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r15,rax
       mov       rdi,rsp
       mov       [rbp-58],rdi
       mov       rdi,rbp
       mov       [rbp-48],rdi
       cmp       qword ptr [rbx+10],0
       jne       near ptr M08_L06
       mov       [rbp-78],rbx
       mov       [rbp-30],rbx
       mov       rdi,[rbp-30]
       test      rdi,rdi
       jne       near ptr M08_L12
       xor       esi,esi
M08_L00:
       lea       rdi,[rbp-30]
       mov       edx,1
       mov       rax,7BC876555BE0
       mov       [rbp-60],rax
       lea       rax,[M08_L01]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       mov       rax,7BC8F4B11020
       call      rax
M08_L01:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M08_L02
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M08_L02:
       mov       rdi,[rbp-68]
       mov       [r15+8],rdi
       mov       rbx,rax
       mov       r14,[rbp-78]
       lea       rdi,[r14+10]
       xor       eax,eax
       lock cmpxchg [rdi],rbx
       test      rax,rax
       je        near ptr M08_L14
       mov       rdi,7BC8776254C0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-78],r14
       mov       [rbp-38],r14
       mov       rdi,[rbp-38]
       test      rdi,rdi
       jne       near ptr M08_L13
       xor       esi,esi
M08_L03:
       lea       rdi,[rbp-38]
       mov       rdx,rbx
       mov       rax,7BC876555C40
       mov       [rbp-60],rax
       lea       rax,[M08_L04]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       call      qword ptr [7BC876555C60]
M08_L04:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M08_L05
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M08_L05:
       mov       rdi,[rbp-68]
       mov       [r15+8],rdi
       mov       rbx,[rbp-78]
M08_L06:
       mov       rdi,[rbx+10]
       mov       rsi,[rdi]
       mov       r15,rsi
       test      r15,r15
       je        short M08_L07
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [r15],rdi
       jne       near ptr M08_L16
M08_L07:
       test      r15,r15
       jne       near ptr M08_L11
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       xor       edi,edi
       mov       [r15+98],edi
       lea       rdi,[r15+8]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      00007BC8F4B0F050
       mov       r14,rax
       test      r14,r14
       jne       short M08_L08
       mov       rdi,rbx
       call      qword ptr [7BC8768FCA50]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|46_0(System.RuntimeType)
       mov       r14,rax
M08_L08:
       mov       rax,[r14+8]
       test      rax,rax
       jne       short M08_L09
       mov       rdi,r14
       call      qword ptr [7BC8768FCDE0]; System.ModuleHandle.GetModuleType(System.Reflection.RuntimeModule)
       mov       r13,rax
       lea       rdi,[r14+8]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,r13
M08_L09:
       cmp       rax,rbx
       sete      dil
       mov       [r15+9C],dil
       mov       rdi,[rbx+10]
       mov       rsi,r15
       xor       edx,edx
       call      00007BC8F4AC5C40
       mov       rbx,rax
       test      rbx,rbx
       je        short M08_L10
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rbx],rdi
       jne       short M08_L17
M08_L10:
       test      rbx,rbx
       je        short M08_L15
       mov       rdi,7BC8776254C4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r15,rbx
M08_L11:
       mov       rdi,7BC8776254C8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,r15
       add       rsp,58
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M08_L12:
       mov       rsi,[rdi+18]
       jmp       near ptr M08_L00
M08_L13:
       mov       rsi,[rdi+18]
       jmp       near ptr M08_L03
M08_L14:
       mov       rdi,7BC8776254D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rbx,r14
       jmp       near ptr M08_L06
M08_L15:
       mov       rdi,7BC8776254CC
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M08_L11
M08_L16:
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M08_L17:
       mov       rsi,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
; Total bytes of code 659
```
```assembly
; System.Reflection.CerHashtable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].get_Item(System.__Canon)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdx
       mov       r15,[rdi]
       test      r15,r15
       je        near ptr M09_L09
       test      rbx,rbx
       je        short M09_L00
       mov       rdi,offset MT_System.String
       cmp       [rbx],rdi
       jne       short M09_L00
       mov       rdi,rbx
       call      qword ptr [7BC8765166B8]; System.String.GetNonRandomizedHashCode()
       jmp       short M09_L01
M09_L00:
       mov       rsi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [rbx],rsi
       jne       near ptr M09_L08
       mov       rdi,[rbx+50]
       mov       rsi,rdi
       sar       rsi,20
       xor       edi,esi
       mov       rsi,[rbx+38]
       mov       rsi,[rsi+18]
       mov       rax,rsi
       sar       rax,20
       xor       esi,eax
       call      qword ptr [7BC8770AC708]; System.HashCode.Combine[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](Int32, Int32)
M09_L01:
       mov       edx,eax
       not       eax
       test      edx,edx
       cmovl     edx,eax
       mov       r14,[r15+8]
       mov       eax,edx
       cdq
       idiv      dword ptr [r14+8]
       mov       r13d,edx
       cmp       r13d,[r14+8]
       jae       near ptr M09_L10
       mov       edi,r13d
       mov       rdi,[r14+rdi*8+10]
       test      rdi,rdi
       je        near ptr M09_L09
M09_L02:
       mov       rsi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [rdi],rsi
       jne       short M09_L03
       mov       rsi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [rbx],rsi
       jne       short M09_L05
       mov       rsi,[rdi+50]
       cmp       rsi,[rbx+50]
       jne       short M09_L05
       mov       rsi,[rdi+38]
       cmp       rsi,[rbx+38]
       jne       short M09_L05
       mov       rdi,[rdi+8]
       mov       rdi,[rdi+8]
       mov       rsi,[rbx+8]
       cmp       rdi,[rsi+8]
       jne       short M09_L05
       jmp       short M09_L04
M09_L03:
       mov       rsi,rbx
       mov       rax,[rdi]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
       test      eax,eax
       je        short M09_L05
M09_L04:
       mov       rax,[r15+10]
       cmp       r13d,[rax+8]
       jae       short M09_L10
       mov       ecx,r13d
       mov       rax,[rax+rcx*8+10]
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M09_L05:
       inc       r13d
       cmp       [r14+8],r13d
       jle       short M09_L07
M09_L06:
       cmp       r13d,[r14+8]
       jae       short M09_L10
       mov       eax,r13d
       mov       rdi,[r14+rax*8+10]
       test      rdi,rdi
       je        short M09_L09
       jmp       near ptr M09_L02
M09_L07:
       sub       r13d,[r14+8]
       jmp       short M09_L06
M09_L08:
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       jmp       near ptr M09_L01
M09_L09:
       xor       eax,eax
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M09_L10:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 352
```
```assembly
; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-28],rax
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       [rbp-30],rax
       mov       r15,rdi
       mov       rbx,rsi
       mov       r14d,edx
       mov       r13d,ecx
       test      rbx,rbx
       je        near ptr M10_L05
       mov       eax,[rbx+8]
       test      eax,eax
       je        near ptr M10_L05
       cmp       r13d,1
       jne       short M10_L00
       movzx     eax,word ptr [rbx+0C]
       cmp       eax,2E
       je        short M10_L00
       cmp       eax,2A
       jne       near ptr M10_L05
M10_L00:
       call      qword ptr [7BC87615DB88]
       mov       rdi,[rax]
       mov       rsi,rbx
       cmp       [rdi],edi
       call      qword ptr [7BC876174E18]; Precode of System.Text.UTF8Encoding.GetByteCount(System.String)
       mov       ecx,eax
       cmp       ecx,400
       ja        short M10_L03
       mov       edi,ecx
       mov       rdx,rdi
       test      rdx,rdx
       je        short M10_L02
       mov       rax,rdx
       add       rax,0F
       and       rax,0FFFFFFFFFFFFFFF0
       neg       rax
       add       rax,rsp
       jb        short M10_L01
       xor       eax,eax
M10_L01:
       test      [rsp],esp
       sub       rsp,1000
       cmp       rsp,rax
       jae       short M10_L01
       mov       rsp,rax
       lea       rdx,[rsp]
M10_L02:
       jmp       short M10_L04
M10_L03:
       movsxd    rdi,ecx
       call      qword ptr [7BC876168C70]
       lea       rdx,[rax+10]
       mov       ecx,[rax+8]
M10_L04:
       mov       rdi,r15
       mov       rsi,rbx
       mov       r8d,r14d
       mov       r9d,r13d
       call      qword ptr [7BC87617D748]; Precode of System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].GetListByName(System.String, System.Span`1<Byte>, MemberListType, CacheType)
       mov       [rbp-28],rax
       jmp       short M10_L06
M10_L05:
       mov       rsi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rsi,[rsi]
       xor       edx,edx
       xor       ecx,ecx
       mov       rdi,r15
       mov       r8d,r14d
       mov       r9d,r13d
       call      qword ptr [7BC87617D748]; Precode of System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].GetListByName(System.String, System.Span`1<Byte>, MemberListType, CacheType)
       mov       [rbp-28],rax
M10_L06:
       lea       rsi,[rbp-28]
       mov       rdi,r15
       mov       rdx,rbx
       mov       ecx,r14d
       call      qword ptr [7BC87617D750]; Precode of System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Insert(System.__Canon[] ByRef, System.String, MemberListType)
       mov       rax,[rbp-28]
       lea       r8,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       r8,[r8]
       cmp       [rbp-30],r8
       je        short M10_L07
       call      qword ptr [7BC87615D0D0]; CORINFO_HELP_FAIL_FAST
M10_L07:
       nop
       lea       rsp,[rbp-20]
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 307
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       push      rbp
       mov       rbp,rsp
       mov       eax,[rdi+8]
       cmp       rax,rsi
       jbe       short M11_L02
       lea       rax,[rdi+rsi*8+10]
       mov       rdi,[rdi]
       mov       rsi,[rdi+30]
       test      rdx,rdx
       je        short M11_L03
       cmp       rsi,[rdx]
       je        short M11_L00
       mov       rcx,offset MT_System.Object[]
       cmp       rdi,rcx
       jne       short M11_L01
M11_L00:
       mov       rdi,rax
       mov       rsi,rdx
       pop       rbp
       jmp       near ptr 00007BC8F4C16340
M11_L01:
       mov       rdi,rax
       pop       rbp
       jmp       qword ptr [7BC876E979D8]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
M11_L02:
       call      qword ptr [7BC8775B7F18]
       int       3
M11_L03:
       xor       ecx,ecx
       mov       [rax],rcx
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       push      rbp
       mov       rbp,rsp
       test      rsi,rsi
       je        short M12_L00
       cmp       [rsi],rdi
       je        short M12_L00
       mov       rax,[rsi]
       mov       rax,[rax+10]
       cmp       rax,rdi
       jne       short M12_L01
M12_L00:
       mov       rax,rsi
       pop       rbp
       ret
M12_L01:
       test      rax,rax
       je        short M12_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M12_L00
       test      rax,rax
       je        short M12_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M12_L00
       test      rax,rax
       je        short M12_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M12_L00
       test      rax,rax
       je        short M12_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M12_L00
       jmp       short M12_L01
M12_L02:
       xor       esi,esi
       jmp       short M12_L00
; Total bytes of code 93
```
```assembly
; System.Array.Resize[[System.__Canon, System.Private.CoreLib]](System.__Canon[] ByRef, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+30]
       mov       [rbp-28],rdi
       mov       r15,rsi
       mov       ebx,edx
       test      ebx,ebx
       jl        near ptr M13_L04
       mov       r14,[r15]
       test      r14,r14
       je        short M13_L02
       cmp       [r14+8],ebx
       je        near ptr M13_L03
       call      qword ptr [7BC876161BF8]
       mov       rdi,rax
       mov       esi,ebx
       call      qword ptr [7BC87615D178]; CORINFO_HELP_NEWARR_1_DIRECT
       mov       r13,rax
       lea       rdi,[r13+10]
       lea       rsi,[r14+10]
       mov       edx,[r14+8]
       cmp       ebx,edx
       cmovg     ebx,edx
       mov       edx,ebx
       shl       rdx,3
       cmp       rdx,4000
       jbe       short M13_L00
       call      qword ptr [7BC87616C120]
       jmp       short M13_L01
M13_L00:
       call      qword ptr [7BC87616C0F8]
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       je        short M13_L01
       call      qword ptr [7BC87615D130]; CORINFO_HELP_POLL_GC
M13_L01:
       mov       rdi,r15
       mov       rsi,r13
       call      qword ptr [7BC87615D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M13_L03
M13_L02:
       call      qword ptr [7BC876161BF8]
       mov       rdi,rax
       mov       esi,ebx
       call      qword ptr [7BC87615D178]; CORINFO_HELP_NEWARR_1_DIRECT
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7BC87615D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
M13_L03:
       nop
       add       rsp,10
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M13_L04:
       mov       edi,45
       mov       esi,0D
       call      qword ptr [7BC876170A58]
       int       3
; Total bytes of code 210
```
```assembly
; System.Reflection.RuntimeMethodInfo.MakeGenericMethod(System.Type[])
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-78],rdi
       mov       r15,rdi
       mov       rbx,rsi
       lea       rdi,[rbp-68]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r14,rax
       mov       rsi,rsp
       mov       [rbp-50],rsi
       mov       rsi,rbp
       mov       [rbp-40],rsi
       test      rbx,rbx
       je        near ptr M14_L13
       mov       r13d,[rbx+8]
       mov       esi,r13d
       mov       rdi,offset MT_System.RuntimeType[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-80],rax
       mov       rdi,[r15+50]
       call      00007BC8F4B15B60
       test      eax,eax
       je        near ptr M14_L14
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M14_L01
       mov       rdx,[rbp-80]
       cmp       [rdx+8],r13d
       jl        near ptr M14_L15
       mov       r12d,10
       mov       [rbp-6C],r13d
M14_L00:
       mov       rdx,[rbp-80]
       mov       rsi,[rbx+r12]
       test      rsi,rsi
       je        near ptr M14_L16
       mov       rdi,offset MT_System.RuntimeType
       cmp       [rsi],rdi
       jne       near ptr M14_L04
       lea       rdi,[rdx+r12]
       call      CORINFO_HELP_ASSIGN_REF
       add       r12,8
       mov       eax,[rbp-6C]
       dec       eax
       mov       [rbp-6C],eax
       jne       short M14_L00
M14_L01:
       xor       edi,edi
       mov       [rbp-30],rdi
       mov       rdi,[r15+50]
       lea       rsi,[rbp-30]
       mov       edx,1
       mov       rax,7BC876968AE8
       mov       [rbp-58],rax
       lea       rax,[M14_L02]
       mov       [rbp-48],rax
       lea       rax,[rbp-68]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7BC8F4B158A0
       call      rax
M14_L02:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M14_L03
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M14_L03:
       mov       rdi,[rbp-60]
       mov       [r14+8],rdi
       mov       rsi,[rbp-30]
       xor       edi,edi
       mov       [rbp-30],rdi
       mov       rdi,[rbp-80]
       call      qword ptr [7BC877525AB8]; System.RuntimeType.SanityCheckGenericArguments(System.RuntimeType[], System.RuntimeType[])
       jmp       short M14_L07
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M14_L04:
       mov       esi,r13d
       mov       rdi,offset MT_System.Type[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r12d,r12d
       cmp       [r14+8],r13d
       jl        near ptr M14_L12
       mov       r12d,10
M14_L05:
       mov       rsi,[rbx+r12]
       lea       rdi,[r14+r12]
       call      CORINFO_HELP_ASSIGN_REF
       add       r12,8
       dec       r13d
       jne       short M14_L05
M14_L06:
       mov       rdi,r15
       mov       rsi,r14
       call      qword ptr [7BC8775BCBD0]
       jmp       short M14_L11
M14_L07:
       mov       r15,[rbp-78]
       mov       rdi,[r15+8]
       mov       rbx,[rdi+8]
       mov       rdi,[r15+50]
       mov       rsi,[r15+38]
       mov       rdx,[rbp-80]
       call      qword ptr [7BC876E9FAB0]; System.RuntimeMethodHandle.<GetStubIfNeeded>g__GetStubIfNeededWorker|47_0(System.RuntimeMethodHandleInternal, System.RuntimeType, System.RuntimeType[])
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7BC876E97498]; System.RuntimeType.GetMethodBase(System.RuntimeType, System.RuntimeMethodHandleInternal)
       mov       rbx,rax
       test      rbx,rbx
       je        short M14_L08
       mov       rsi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [rbx],rsi
       jne       short M14_L09
M14_L08:
       jmp       short M14_L10
M14_L09:
       mov       rsi,rax
       mov       rdi,offset MT_System.Reflection.MethodInfo
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rbx,rax
       jmp       short M14_L08
M14_L10:
       mov       rax,rbx
M14_L11:
       add       rsp,58
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M14_L12:
       mov       edi,r12d
       mov       rsi,[rbx+rdi*8+10]
       cmp       r12d,[r14+8]
       jae       near ptr M14_L17
       mov       edi,r12d
       lea       rdi,[r14+rdi*8+10]
       call      CORINFO_HELP_ASSIGN_REF
       inc       r12d
       cmp       r13d,r12d
       jg        short M14_L12
       jmp       near ptr M14_L06
M14_L13:
       mov       edi,1A8B4
       mov       rsi,7BC875644000
       call      qword ptr [7BC87651EF40]
       mov       rdi,rax
       call      qword ptr [7BC8775B7FC0]
       int       3
M14_L14:
       mov       rdi,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7BC8775BCBA0]
       mov       rdi,rax
       mov       rsi,r15
       call      qword ptr [7BC8775BCBB8]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7BC876E946D8]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M14_L15:
       mov       rdx,[rbp-80]
       mov       edi,r12d
       mov       rsi,[rbx+rdi*8+10]
       test      rsi,rsi
       je        short M14_L16
       mov       rax,offset MT_System.RuntimeType
       cmp       [rsi],rax
       jne       near ptr M14_L04
       cmp       r12d,[rdx+8]
       jae       short M14_L17
       lea       rdi,[rdx+rdi*8+10]
       call      CORINFO_HELP_ASSIGN_REF
       inc       r12d
       cmp       r13d,r12d
       jg        short M14_L15
       jmp       near ptr M14_L01
M14_L16:
       xor       edi,edi
       call      qword ptr [7BC8775B7FC0]
       int       3
M14_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       push      rax
       vzeroupper
       mov       rdx,rdi
       mov       rdi,[rbp-78]
       mov       rsi,[rbp-80]
       call      qword ptr [7BC8775BCBE8]
       call      CORINFO_HELP_RETHROW
       int       3
; Total bytes of code 767
```
```assembly
; System.Reflection.RuntimeMethodInfo.Invoke(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,208
       vzeroupper
       lea       rbp,[rsp+230]
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-1A0],xmm8
       vmovdqa   xmmword ptr [rbp-190],xmm8
       mov       rax,0FFFFFFFFFFFFFEB0
M15_L00:
       vmovdqa   xmmword ptr [rbp+rax-30],xmm8
       vmovdqa   xmmword ptr [rbp+rax-20],xmm8
       vmovdqa   xmmword ptr [rbp+rax-10],xmm8
       add       rax,30
       jne       short M15_L00
       mov       [rbp-2C],edx
       mov       [rbp-148],rcx
       mov       [rbp-158],r9
       mov       rbx,rdi
       mov       r14,rsi
       mov       r15,r8
M15_L01:
       lea       rdi,[rbp-100]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       [rbp-0C8],rax
       mov       rdi,rsp
       mov       [rbp-0E8],rdi
       mov       rdi,rbp
       mov       [rbp-0D8],rdi
       cmp       qword ptr [rbx+48],0
       jne       near ptr M15_L04
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-160],rax
       mov       rcx,[rbx+30]
       test      rcx,rcx
       jne       short M15_L02
       mov       rdi,rbx
       call      qword ptr [7BC8768FD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rcx,rax
M15_L02:
       mov       rcx,[rcx+8]
       mov       [rbp-218],rcx
       mov       [rbp-170],rcx
       mov       rax,[rbp-160]
       lea       rdi,[rax+30]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-160]
       lea       rdi,[rax+28]
       mov       rsi,[rbp-170]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-218]
       mov       ecx,[rcx+8]
       mov       rax,[rbp-160]
       mov       [rax+40],ecx
       lea       rcx,[rax+44]
       lea       rsi,[rax+38]
       lea       rdx,[rax+20]
       mov       rdi,[rbp-170]
       call      qword ptr [7BC8768FD2F0]; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[rbx+30]
       test      rsi,rsi
       jne       short M15_L03
       mov       rdi,rbx
       call      qword ptr [7BC8768FD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M15_L03:
       mov       rax,[rbp-160]
       lea       rdi,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      qword ptr [7BC8768FD398]; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       rcx,[rbp-160]
       mov       [rcx+3C],eax
       mov       rdi,offset MT_System.Reflection.InvokerEmitUtil+InvokeFunc_RefArgs
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-168],rax
       lea       rdi,[rax+8]
       mov       rsi,[rbp-160]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       mov       rax,[rbp-168]
       mov       [rax+18],rdi
       mov       rcx,[rbp-160]
       lea       rdi,[rcx+18]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-160]
       call      CORINFO_HELP_ASSIGN_REF
M15_L04:
       mov       rdi,[rbx+48]
       test      dword ptr [rdi+3C],102
       jne       near ptr M15_L144
       test      byte ptr [rbx+5C],10
       je        near ptr M15_L145
M15_L05:
       test      r15,r15
       je        near ptr M15_L146
       mov       ecx,[r15+8]
M15_L06:
       mov       rdx,[rbx+30]
       test      rdx,rdx
       jne       short M15_L07
       mov       [rbp-30],ecx
       mov       rdi,rbx
       call      qword ptr [7BC8768FD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rdx,rax
       mov       ecx,[rbp-30]
M15_L07:
       mov       rdi,[rdx+8]
       cmp       [rdi+8],ecx
       jne       near ptr M15_L147
       cmp       ecx,4
       ja        near ptr M15_L148
       mov       edi,ecx
       lea       rcx,[7BC8765A5280]
       mov       ecx,[rcx+rdi*4]
       lea       rdx,[M15_L01]
       add       rcx,rdx
       jmp       rcx
       cmp       qword ptr [rbx+48],0
       jne       near ptr M15_L10
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-180],rax
       mov       rcx,[rbx+30]
       test      rcx,rcx
       jne       short M15_L08
       mov       rdi,rbx
       call      qword ptr [7BC8768FD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rcx,rax
M15_L08:
       mov       rcx,[rcx+8]
       mov       [rbp-220],rcx
       mov       [rbp-190],rcx
       mov       rax,[rbp-180]
       lea       rdi,[rax+30]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-180]
       lea       rdi,[rax+28]
       mov       rsi,[rbp-190]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-220]
       mov       ecx,[rcx+8]
       mov       rax,[rbp-180]
       mov       [rax+40],ecx
       lea       rcx,[rax+44]
       lea       rsi,[rax+38]
       lea       rdx,[rax+20]
       mov       rdi,[rbp-190]
       call      qword ptr [7BC8768FD2F0]; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[rbx+30]
       test      rsi,rsi
       jne       short M15_L09
       mov       rdi,rbx
       call      qword ptr [7BC8768FD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M15_L09:
       mov       rax,[rbp-180]
       lea       rdi,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      qword ptr [7BC8768FD398]; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       rcx,[rbp-180]
       mov       [rcx+3C],eax
       mov       rdi,offset MT_System.Reflection.InvokerEmitUtil+InvokeFunc_RefArgs
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-188],rax
       lea       rdi,[rax+8]
       mov       rsi,[rbp-180]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       mov       rax,[rbp-188]
       mov       [rax+18],rdi
       mov       rcx,[rbp-180]
       lea       rdi,[rcx+18]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-180]
       call      CORINFO_HELP_ASSIGN_REF
M15_L10:
       mov       rbx,[rbx+48]
       mov       [rbp-198],rbx
       cmp       [rbx],bl
       vxorps    ymm2,ymm2,ymm2
       vmovdqu   ymmword ptr [rbp-58],ymm2
       vmovdqu   xmmword ptr [rbp-40],xmm2
       mov       r9d,[rbx+40]
       mov       r10d,r9d
       cmp       r10d,4
       ja        near ptr M15_L151
       mov       [rbp-104],r10d
       mov       [rbp-108],r9d
       test      byte ptr [rbx+38],2
       je        near ptr M15_L152
M15_L11:
       test      r15,r15
       jne       near ptr M15_L26
       xor       ecx,ecx
       xor       edx,edx
M15_L12:
       mov       [rbp-210],rcx
       mov       [rbp-10C],edx
       xor       esi,esi
       cmp       esi,edx
       jl        near ptr M15_L55
M15_L13:
       xor       edx,edx
       mov       [rbp-68],rdx
       mov       rbx,[rbp-198]
       mov       rax,[rbx+10]
       test      rax,rax
       je        near ptr M15_L173
       lea       rdx,[rbp-58]
       mov       ecx,[rbp-104]
       mov       rsi,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r13,rax
M15_L14:
       mov       r14d,[rbp-104]
       mov       r12d,[rbp-108]
       xor       eax,eax
       mov       edx,[r15+8]
       mov       ecx,edx
       test      ecx,ecx
       jle       near ptr M15_L28
       mov       [rbp-12C],ecx
       cmp       ecx,r12d
       jg        near ptr M15_L24
       jmp       short M15_L17
M15_L15:
       movsxd    rsi,dword ptr [rbp-0B4]
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
M15_L16:
       inc       eax
       cmp       [rbp-12C],eax
       jle       near ptr M15_L28
M15_L17:
       lea       rdi,[rbp-38]
       mov       edx,eax
       cmp       byte ptr [rdi+rdx],0
       je        short M15_L16
       mov       r14,[rbx+20]
       cmp       eax,[r14+8]
       jae       near ptr M15_L181
       mov       edi,eax
       test      byte ptr [r14+rdi*4+10],4
       je        short M15_L21
       lea       rdi,[rbp-58]
       mov       [rbp-0B4],eax
       mov       edx,eax
       mov       rdx,[rdi+rdx*8]
       test      rdx,rdx
       je        short M15_L20
       mov       r14,[rdx]
       mov       edi,[r14]
       and       edi,0F0000
       cmp       edi,50000
       jne       short M15_L15
       lea       r12,[rdx+8]
       cmp       byte ptr [r12],0
       jne       short M15_L19
       xor       edx,edx
M15_L18:
       jmp       short M15_L15
M15_L19:
       mov       rdi,r14
       call      00007BC8F4A850C0
       mov       rdi,rax
       mov       esi,[r14+38]
       add       rsi,r12
       call      qword ptr [7BC8770A5BA8]; System.Runtime.CompilerServices.CastHelpers.Box(System.Runtime.CompilerServices.MethodTable*, Byte ByRef)
       mov       rdx,rax
       jmp       short M15_L18
M15_L20:
       xor       edx,edx
       jmp       near ptr M15_L15
M15_L21:
       lea       rdx,[rbp-58]
       mov       esi,eax
       mov       rdx,[rdx+rsi*8]
       mov       [rbp-0B4],eax
       movsxd    rsi,eax
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
       jmp       near ptr M15_L16
M15_L22:
       movsxd    rsi,dword ptr [rbp-0B4]
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
M15_L23:
       inc       eax
       mov       ecx,[rbp-12C]
       cmp       ecx,eax
       mov       [rbp-12C],ecx
       jle       near ptr M15_L28
M15_L24:
       cmp       eax,r12d
       jae       near ptr M15_L181
       lea       rdi,[rbp-38]
       mov       edx,eax
       cmp       byte ptr [rdi+rdx],0
       je        short M15_L23
       mov       rdi,[rbx+20]
       cmp       eax,[rdi+8]
       jae       near ptr M15_L181
       mov       edx,eax
       test      byte ptr [rdi+rdx*4+10],4
       je        short M15_L25
       cmp       eax,r14d
       jae       near ptr M15_L181
       lea       rdi,[rbp-58]
       mov       [rbp-0B4],eax
       mov       edx,eax
       mov       rdx,[rdi+rdx*8]
       test      rdx,rdx
       jne       near ptr M15_L174
       jmp       near ptr M15_L178
M15_L25:
       cmp       eax,r14d
       jae       near ptr M15_L181
       lea       rdx,[rbp-58]
       mov       esi,eax
       mov       rdx,[rdx+rsi*8]
       mov       [rbp-0B4],eax
       movsxd    rsi,eax
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
       jmp       near ptr M15_L23
M15_L26:
       lea       rcx,[r15+10]
       mov       [rbp-150],r15
       mov       edx,[r15+8]
       mov       r15,[rbp-150]
       jmp       near ptr M15_L12
M15_L27:
       xor       edi,edi
       jmp       near ptr M15_L57
M15_L28:
       mov       rax,r13
       add       rsp,208
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M15_L29:
       mov       rsi,[rdi+18]
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       jmp       near ptr M15_L60
M15_L30:
       mov       rax,[rbp-1C8]
       mov       rcx,[rbp-1A8]
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M15_L64
M15_L31:
       mov       rax,[rbp-1C8]
       jmp       near ptr M15_L64
M15_L32:
       xor       edi,edi
       jmp       near ptr M15_L66
M15_L33:
       mov       esi,[r14+4]
       add       esi,0FFFFFFF0
       shr       rsi,3
       call      qword ptr [7BC877525338]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M15_L38
M15_L34:
       mov       rsi,[r13]
       mov       r14,[rbp-118]
       mov       edx,[r14]
       and       edx,0F0000
       cmp       edx,50000
       jne       short M15_L37
       mov       rdx,[r14+30]
       mov       rdx,[rdx]
       cmp       [rdx],rsi
       jne       short M15_L37
       mov       byte ptr [rdi],1
       mov       esi,[r14+38]
       add       rdi,rsi
       mov       r12d,[r14+3C]
       lea       rsi,[r13+8]
       test      dword ptr [r14],1000000
       je        short M15_L36
       mov       edx,r12d
       cmp       rdx,4000
       ja        short M15_L35
       call      00007BC8F4A80FB0
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M15_L38
       jmp       near ptr M15_L154
M15_L35:
       call      qword ptr [7BC8775BC708]
       jmp       short M15_L38
M15_L36:
       mov       edx,r12d
       call      qword ptr [7BC876515800]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M15_L38
M15_L37:
       mov       rsi,r14
       mov       rdx,r13
       call      qword ptr [7BC8775BD608]
M15_L38:
       mov       [rbp-68],r15
M15_L39:
       mov       r14d,1
       mov       edi,r14d
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M15_L53
M15_L40:
       cmp       qword ptr [rbp-68],0
       jne       near ptr M15_L44
       mov       rdi,[r15+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       near ptr M15_L156
M15_L41:
       cmp       ebx,0F
       je        short M15_L43
       mov       rdi,[r15+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       near ptr M15_L157
M15_L42:
       cmp       ebx,1B
       je        short M15_L43
       mov       rdi,r15
       call      qword ptr [7BC8768FCF30]; System.RuntimeType.get_IsActualValueType()
       test      eax,eax
       je        near ptr M15_L81
       mov       rdi,r15
       call      qword ptr [7BC87564A2A0]; Precode of System.RuntimeType.get_IsByRefLike()
       test      eax,eax
       jne       near ptr M15_L89
       mov       rdi,r15
       xor       esi,esi
       call      qword ptr [7BC8775BD620]
       mov       [rbp-68],rax
       jmp       near ptr M15_L81
M15_L43:
       mov       rdi,offset MT_System.IntPtr
       call      CORINFO_HELP_NEWSFAST
       xor       edi,edi
       mov       [rax+8],rdi
       mov       [rbp-68],rax
       jmp       near ptr M15_L81
M15_L44:
       mov       rdi,[r15+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       near ptr M15_L158
M15_L45:
       cmp       ebx,0F
       je        short M15_L46
       mov       rdi,r15
       call      qword ptr [7BC87564A328]; Precode of System.RuntimeType.get_IsEnum()
       test      eax,eax
       jne       short M15_L46
       mov       rdi,r15
       call      qword ptr [7BC8768F4918]; System.RuntimeType.GetCorElementType()
       mov       edi,3003FFC
       bt        edi,eax
       jb        short M15_L46
       mov       rdi,r15
       call      qword ptr [7BC8768F4918]; System.RuntimeType.GetCorElementType()
       cmp       eax,1B
       jne       short M15_L47
M15_L46:
       lea       rsi,[rbp-68]
       mov       rdi,r15
       call      qword ptr [7BC8775BD638]
       mov       ebx,eax
       jmp       near ptr M15_L82
M15_L47:
       mov       ebx,1
       jmp       near ptr M15_L82
M15_L48:
       lea       rdx,[rbp-80]
       lea       rsi,[rbp-68]
       mov       rdi,r15
       call      qword ptr [7BC8775BD668]
       mov       ebx,eax
       test      ebx,ebx
       mov       r15,[rbp-1A8]
       je        near ptr M15_L159
       jmp       short M15_L51
M15_L49:
       mov       [rbp-148],r13
       jmp       short M15_L51
M15_L50:
       mov       [rbp-148],r13
M15_L51:
       cmp       ebx,1
       je        near ptr M15_L165
       cmp       ebx,2
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       je        near ptr M15_L168
M15_L52:
       xor       edi,edi
M15_L53:
       mov       r12,[rbp-1B8]
       mov       [r12],dil
       mov       esi,[rbp-5C]
       mov       r8,[rbp-138]
M15_L54:
       mov       [rbp-5C],esi
       cmp       esi,[rbp-104]
       jae       near ptr M15_L181
       lea       rdi,[rbp-58]
       lea       rdi,[rdi+r8*8]
       mov       rsi,[rbp-68]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       r12d,[rbp-5C]
       inc       r12d
       mov       edi,[rbp-10C]
       cmp       r12d,edi
       mov       edx,edi
       mov       esi,r12d
       mov       rcx,[rbp-210]
       jge       near ptr M15_L13
       mov       rbx,[rbp-198]
M15_L55:
       cmp       esi,edx
       jae       near ptr M15_L181
       mov       r8d,esi
       mov       [rbp-138],r8
       mov       rdi,[rcx+r8*8]
       mov       [rbp-68],rdi
       mov       rdi,[rbx+28]
       mov       [rbp-5C],esi
       cmp       esi,[rdi+8]
       jae       near ptr M15_L181
       mov       r11,[rdi+r8*8+10]
       mov       [rbp-1A8],r11
       mov       rdi,[rbp-68]
       mov       r12,7BA915000320
       cmp       rdi,[r12]
       jne       near ptr M15_L65
       mov       rdi,[rbx+30]
       mov       r12,[rdi]
       mov       r12,[r12+50]
       call      qword ptr [r12+10]
       mov       r12d,[rbp-5C]
       cmp       r12d,edx
       jae       near ptr M15_L181
       mov       rcx,[rbp-138]
       mov       rax,[rax+rcx*8]
       mov       [rbp-1C0],rax
       mov       rdi,rax
       mov       rdx,[rax]
       mov       rdx,[rdx+48]
       mov       [rbp-128],rdx
       call      qword ptr [rdx+8]
       mov       [rbp-228],rax
       test      byte ptr [7BC8774E0518],1
       je        near ptr M15_L153
M15_L56:
       mov       rdi,7BA915001850
       mov       rax,[rbp-228]
       cmp       rax,[rdi]
       je        near ptr M15_L163
       mov       rdi,[rbp-1C0]
       mov       rdx,[rbp-128]
       call      qword ptr [rdx+8]
       mov       rcx,[rbp-1A8]
       mov       rdi,[rcx+18]
       test      dil,2
       jne       near ptr M15_L27
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M15_L57:
       test      edi,edi
       je        near ptr M15_L64
       mov       [rbp-1C8],rax
       test      rax,rax
       je        near ptr M15_L31
       mov       [rbp-1D0],rcx
       mov       rdi,rcx
       mov       rsi,[rcx]
       mov       rsi,[rsi+68]
       call      qword ptr [rsi]
       test      eax,eax
       je        short M15_L59
M15_L58:
       mov       rdi,[rbp-1D0]
       mov       rax,[rdi]
       mov       rax,[rax+68]
       call      qword ptr [rax+8]
       mov       rdi,rax
       mov       [rbp-1D0],rax
       mov       rcx,[rax]
       mov       rcx,[rcx+68]
       call      qword ptr [rcx]
       test      eax,eax
       jne       short M15_L58
M15_L59:
       mov       rdi,[rbp-1D0]
       mov       rax,[rdi]
       mov       rax,[rax+98]
       call      qword ptr [rax+8]
       xor       edi,edi
       mov       [rbp-70],rdi
       test      rax,rax
       je        near ptr M15_L164
       mov       [rbp-78],rax
       mov       rdi,[rbp-78]
       test      rdi,rdi
       jne       near ptr M15_L29
       xor       esi,esi
       mov       [rbp-150],r15
       mov       [rbp-140],r14
M15_L60:
       lea       rdi,[rbp-78]
       lea       rdx,[rbp-70]
       xor       ecx,ecx
       mov       rax,7BC876555FE0
       mov       [rbp-0F0],rax
       lea       rax,[M15_L61]
       mov       [rbp-0E0],rax
       lea       rax,[rbp-100]
       mov       r8,[rbp-0C8]
       mov       [r8+8],rax
       mov       byte ptr [r8+4],0
       mov       rax,7BC8F4B124D0
       call      rax
M15_L61:
       mov       rbx,[rbp-0C8]
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M15_L62
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M15_L62:
       mov       rdi,[rbp-0F8]
       mov       [rbx+8],rdi
       mov       rdi,[rbp-70]
       xor       eax,eax
       mov       [rbp-70],rax
       test      rdi,rdi
       jne       short M15_L63
       mov       rdi,7BA915000318
       mov       rdi,[rdi]
M15_L63:
       cmp       dword ptr [rdi+8],0
       jbe       near ptr M15_L181
       mov       r15,[rdi+10]
       mov       rdi,r15
       mov       rax,[r15]
       mov       rax,[rax+70]
       call      qword ptr [rax+30]
       test      eax,eax
       je        near ptr M15_L30
       mov       rdi,r15
       mov       rsi,[rbp-1C8]
       call      qword ptr [7BC8775BD5F0]
       mov       r15,rax
       mov       rax,r15
       mov       rcx,[rbp-1A8]
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
M15_L64:
       mov       [rbp-68],rax
       mov       eax,[rbp-108]
       cmp       r12d,eax
       jae       near ptr M15_L181
       lea       rdi,[rbp-38]
       mov       rdx,[rbp-138]
       mov       byte ptr [rdi+rdx],1
       mov       [rbp-5C],r12d
       mov       rbx,[rbp-198]
M15_L65:
       cmp       qword ptr [rbp-68],0
       jne       near ptr M15_L93
       mov       rdi,[rbx+20]
       mov       esi,[rbp-5C]
       cmp       esi,[rdi+8]
       jae       near ptr M15_L181
       mov       r8,[rbp-138]
       test      byte ptr [rdi+r8*4+10],2
       je        near ptr M15_L54
       mov       [rbp-5C],esi
       cmp       esi,[rbp-108]
       jae       near ptr M15_L181
       lea       r12,[rbp-38]
       add       r12,r8
       mov       [rbp-1B8],r12
       mov       rdi,[rbp-68]
       mov       r11,[rbp-1A8]
       mov       r13d,[r11+18]
       test      rdi,rdi
       setne     dil
       movzx     edi,dil
       test      edi,edi
       je        near ptr M15_L69
       mov       rdi,[r11+18]
       test      dil,2
       jne       near ptr M15_L32
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M15_L66:
       test      edi,edi
       je        near ptr M15_L52
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       mov       r13,[rbp-68]
       mov       [rbp-1D8],r13
       mov       rdi,[r11+18]
       mov       [rbp-118],rdi
       xor       r14d,r14d
       mov       [rbp-88],r14
       lea       rsi,[rbp-88]
       mov       r14,7BC876555668
       mov       [rbp-0F0],r14
       lea       r14,[M15_L67]
       mov       [rbp-0E0],r14
       lea       r14,[rbp-100]
       mov       rax,[rbp-0C8]
       mov       [rax+8],r14
       mov       byte ptr [rax+4],0
       mov       r11,7BC8F4B09150
       call      r11
M15_L67:
       mov       rbx,[rbp-0C8]
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M15_L68
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M15_L68:
       mov       rsi,[rbp-0F8]
       mov       [rbx+8],rsi
       mov       r15,[rbp-88]
       xor       esi,esi
       mov       [rbp-88],rsi
       cmp       [r15],r15b
       lea       rdi,[r15+8]
       mov       r13,[rbp-1D8]
       test      r13,r13
       jne       near ptr M15_L34
       mov       r14,[rbp-118]
       test      dword ptr [r14],1000000
       jne       near ptr M15_L33
       mov       esi,[r14+38]
       add       esi,[r14+3C]
       call      qword ptr [7BC8765157D0]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       jmp       near ptr M15_L38
M15_L69:
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       mov       byte ptr [rbp-80],0
       mov       rdi,[r11+18]
       mov       r13,7BC8F4A853B0
       call      r13
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       near ptr M15_L155
M15_L70:
       cmp       ebx,10
       jne       near ptr M15_L40
       mov       rdi,[r15+18]
       call      00007BC8F4B0F320
       test      rax,rax
       jne       near ptr M15_L83
       xor       ebx,ebx
M15_L71:
       mov       [rbp-1E0],rbx
       mov       dword ptr [rbp-80],1
       mov       rdi,rbx
       mov       rsi,[rbp-68]
       mov       rdi,[rdi+18]
       test      rsi,rsi
       je        near ptr M15_L76
       mov       rax,[rsi]
       cmp       rax,rdi
       je        near ptr M15_L76
       mov       rcx,7BA915000038
       mov       r14,[rcx]
       add       r14,10
       rorx      rcx,rax,20
       xor       rcx,rdi
       mov       rdx,9E3779B97F4A7C15
       imul      rcx,rdx
       mov       edx,[r14]
       shrx      rcx,rcx,rdx
       xor       edx,edx
M15_L72:
       lea       r8d,[rcx+1]
       movsxd    r8,r8d
       lea       r8,[r8+r8*2]
       lea       r8,[r14+r8*8]
       mov       r9d,[r8]
       and       r9d,0FFFFFFFE
       cmp       [r8+8],rax
       jne       short M15_L73
       mov       r10,rdi
       xor       r10,[r8+10]
       cmp       r10,1
       jbe       near ptr M15_L84
M15_L73:
       test      r9d,r9d
       je        short M15_L74
       inc       edx
       add       ecx,edx
       and       ecx,[r14+4]
       cmp       edx,8
       jl        short M15_L72
M15_L74:
       mov       r10d,2
M15_L75:
       cmp       r10d,1
       je        short M15_L76
       test      r10d,r10d
       jne       near ptr M15_L85
       xor       esi,esi
M15_L76:
       mov       rax,rsi
M15_L77:
       test      rax,rax
       setne     dil
       movzx     edi,dil
       test      edi,edi
       je        near ptr M15_L88
       mov       rdi,[rbx+18]
       test      dil,2
       jne       near ptr M15_L86
       mov       edi,[rdi]
       and       edi,0C0000
       cmp       edi,40000
       sete      dil
       movzx     edi,dil
M15_L78:
       test      edi,edi
       je        near ptr M15_L81
       mov       rdi,rbx
       call      qword ptr [7BC8768FD5D8]; System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        near ptr M15_L87
       mov       r14,[rbp-68]
       mov       [rbp-1E8],r14
       mov       r13,[rbx+18]
       xor       edi,edi
       mov       [rbp-90],rdi
       mov       rdi,r13
       lea       rsi,[rbp-90]
       mov       rax,7BC876555668
       mov       [rbp-0F0],rax
       lea       rax,[M15_L79]
       mov       [rbp-0E0],rax
       lea       rax,[rbp-100]
       mov       r12,[rbp-0C8]
       mov       [r12+8],rax
       mov       byte ptr [r12+4],0
       mov       rax,7BC8F4B09150
       call      rax
M15_L79:
       mov       byte ptr [r12+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M15_L80
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M15_L80:
       mov       rdi,[rbp-0F8]
       mov       [r12+8],rdi
       mov       rbx,[rbp-90]
       xor       edi,edi
       mov       [rbp-90],rdi
       cmp       [rbx],bl
       lea       rdi,[rbx+8]
       mov       rsi,r13
       mov       rdx,[rbp-1E8]
       call      qword ptr [7BC876515890]
       mov       [rbp-68],rbx
       mov       r15,[rbp-1A8]
M15_L81:
       xor       ebx,ebx
M15_L82:
       test      ebx,ebx
       je        near ptr M15_L91
       cmp       ebx,1
       jne       near ptr M15_L51
       test      dword ptr [rbp-2C],10000
       jne       near ptr M15_L51
       mov       r13,[rbp-148]
       test      r13,r13
       je        near ptr M15_L50
       call      qword ptr [7BC8775261D8]; System.Type.get_DefaultBinder()
       cmp       rax,r13
       je        near ptr M15_L49
       mov       rdi,r13
       mov       rsi,[rbp-68]
       mov       rdx,r15
       mov       rcx,[rbp-158]
       mov       [rbp-148],r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-68],rax
       mov       rdi,r15
       mov       rsi,[rbp-68]
       call      qword ptr [7BC87564A480]; Precode of System.RuntimeType.IsInstanceOfType(System.Object)
       test      eax,eax
       je        near ptr M15_L48
       mov       rdi,r15
       call      qword ptr [7BC8768FD5D8]; System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        near ptr M15_L39
       mov       rdi,[rbp-68]
       mov       rsi,r15
       call      qword ptr [7BC8775BD650]
       mov       [rbp-68],rax
       jmp       near ptr M15_L39
M15_L83:
       mov       rdi,rax
       call      qword ptr [7BC876515848]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rbx,rax
       mov       r15,[rbp-1A8]
       jmp       near ptr M15_L71
M15_L84:
       cmp       r9d,[r8]
       jne       near ptr M15_L74
       jmp       near ptr M15_L75
M15_L85:
       call      qword ptr [7BC87651F7F8]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       jmp       near ptr M15_L77
M15_L86:
       xor       edi,edi
       jmp       near ptr M15_L78
M15_L87:
       mov       rdi,rbx
       mov       rsi,[rbp-68]
       call      qword ptr [7BC8775BD620]
       mov       [rbp-68],rax
       jmp       near ptr M15_L81
M15_L88:
       cmp       qword ptr [rbp-68],0
       jne       near ptr M15_L47
       mov       rdi,rbx
       cmp       [rdi],edi
       call      qword ptr [7BC8768FCF30]; System.RuntimeType.get_IsActualValueType()
       test      eax,eax
       je        near ptr M15_L81
       mov       rdi,rbx
       call      qword ptr [7BC87564A2A0]; Precode of System.RuntimeType.get_IsByRefLike()
       test      eax,eax
       je        short M15_L90
M15_L89:
       mov       ebx,2
       jmp       near ptr M15_L82
M15_L90:
       mov       rdi,rbx
       xor       esi,esi
       call      qword ptr [7BC8775BD620]
       mov       [rbp-68],rax
       jmp       near ptr M15_L81
M15_L91:
       mov       r14,[rbp-140]
M15_L92:
       movzx     edi,byte ptr [rbp-80]
       mov       r15,[rbp-150]
       jmp       near ptr M15_L53
M15_L93:
       mov       rdi,[rbp-68]
       call      qword ptr [7BC8768FD590]; System.Object.GetType()
       mov       r12,[rbp-1A8]
       cmp       rax,r12
       je        near ptr M15_L143
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       mov       rdi,[r12+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-1A8]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       near ptr M15_L160
M15_L94:
       cmp       ebx,10
       jne       near ptr M15_L123
       mov       rdi,[r12+18]
       call      00007BC8F4B0F320
       test      rax,rax
       jne       near ptr M15_L104
       xor       ebx,ebx
M15_L95:
       mov       [rbp-1F0],rbx
       mov       rdi,[rbp-68]
       call      qword ptr [7BC8768FD590]; System.Object.GetType()
       cmp       rax,rbx
       jne       near ptr M15_L123
       mov       rdi,rbx
       mov       r12,[rdi+18]
       test      r12b,2
       je        near ptr M15_L108
       call      qword ptr [7BC876E9C750]; System.RuntimeType.GetBaseType()
       test      rax,rax
       je        short M15_L97
M15_L96:
       mov       rdi,7BC8F0805C10
       cmp       rax,rdi
       je        near ptr M15_L107
       mov       rdi,rax
       call      qword ptr [7BC876E9C750]; System.RuntimeType.GetBaseType()
       test      rax,rax
       jne       short M15_L96
M15_L97:
       xor       edi,edi
M15_L98:
       test      edi,edi
       je        near ptr M15_L103
       mov       r15,[rbp-68]
       test      r15,r15
       jne       near ptr M15_L117
       mov       rdi,[rbx+18]
       test      dil,2
       jne       near ptr M15_L109
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M15_L99:
       test      edi,edi
       je        near ptr M15_L111
       mov       r15,[rbx+18]
       xor       edi,edi
       mov       [rbp-98],rdi
       mov       rdi,r15
       lea       rsi,[rbp-98]
       mov       rax,7BC876555668
       mov       [rbp-0F0],rax
       lea       rax,[M15_L100]
       mov       [rbp-0E0],rax
       lea       rax,[rbp-100]
       mov       r12,[rbp-0C8]
       mov       [r12+8],rax
       mov       byte ptr [r12+4],0
       mov       rax,7BC8F4B09150
       call      rax
M15_L100:
       mov       byte ptr [r12+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M15_L101
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M15_L101:
       mov       rsi,[rbp-0F8]
       mov       [r12+8],rsi
       mov       rbx,[rbp-98]
       xor       esi,esi
       mov       [rbp-98],rsi
       cmp       [rbx],bl
       lea       rdi,[rbx+8]
       test      dword ptr [r15],1000000
       jne       near ptr M15_L110
       mov       esi,[r15+38]
       add       esi,[r15+3C]
       call      qword ptr [7BC8765157D0]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
M15_L102:
       mov       [rbp-68],rbx
M15_L103:
       mov       ebx,[rbp-5C]
       mov       r15d,[rbp-108]
       cmp       ebx,r15d
       jae       near ptr M15_L181
       lea       rdi,[rbp-38]
       mov       r14,[rbp-138]
       mov       byte ptr [rdi+r14],1
       mov       esi,ebx
       mov       r8,r14
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M15_L54
M15_L104:
       test      al,2
       jne       near ptr M15_L161
       mov       rdi,[rax+20]
       add       rdi,10
       mov       rbx,[rdi]
M15_L105:
       test      rbx,rbx
       je        near ptr M15_L162
M15_L106:
       jmp       near ptr M15_L95
M15_L107:
       mov       edi,1
       jmp       near ptr M15_L98
M15_L108:
       mov       edi,[r12]
       and       edi,0C0000
       cmp       edi,40000
       sete      dil
       movzx     edi,dil
       jmp       near ptr M15_L98
M15_L109:
       xor       edi,edi
       jmp       near ptr M15_L99
M15_L110:
       mov       esi,[r15+4]
       add       esi,0FFFFFFF0
       shr       rsi,3
       call      qword ptr [7BC877525338]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M15_L102
M15_L111:
       cmp       qword ptr [rbx+10],0
       je        short M15_L112
       mov       rdi,[rbx+10]
       mov       rax,[rdi]
       test      rax,rax
       je        short M15_L112
       jmp       short M15_L113
M15_L112:
       mov       rdi,rbx
       call      qword ptr [7BC8768FCA08]; System.RuntimeType.InitializeCache()
M15_L113:
       mov       rsi,[rax+80]
       test      rsi,rsi
       je        short M15_L115
       mov       rdi,[rsi]
       mov       rax,offset MT_System.RuntimeType+CreateUninitializedCache
       cmp       rdi,rax
       je        short M15_L114
       mov       rax,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       rdi,rax
       jne       short M15_L115
       mov       rax,[rsi+10]
       test      rax,rax
       je        short M15_L115
       jmp       short M15_L116
M15_L114:
       mov       rax,rsi
       jmp       short M15_L116
M15_L115:
       mov       rsi,rbx
       mov       rdi,offset MT_System.RuntimeType+IGenericCacheEntry<System.RuntimeType+CreateUninitializedCache>
       call      qword ptr [7BC8768FF630]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
M15_L116:
       mov       rcx,[rax+8]
       mov       rdi,[rax+10]
       call      rcx
       mov       rbx,rax
       mov       r12,[rbp-0C8]
       jmp       near ptr M15_L102
M15_L117:
       add       r15,8
       cmp       qword ptr [rbx+10],0
       je        short M15_L118
       mov       rdi,[rbx+10]
       mov       rax,[rdi]
       test      rax,rax
       je        short M15_L118
       jmp       short M15_L119
M15_L118:
       mov       rdi,rbx
       call      qword ptr [7BC8768FCA08]; System.RuntimeType.InitializeCache()
M15_L119:
       mov       rsi,[rax+80]
       test      rsi,rsi
       je        short M15_L121
       mov       rdi,[rsi]
       mov       rax,offset MT_System.RuntimeType+BoxCache
       cmp       rdi,rax
       je        short M15_L120
       mov       rax,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       rdi,rax
       jne       short M15_L121
       mov       rdi,[rsi+30]
       test      rdi,rdi
       je        short M15_L121
       jmp       short M15_L122
M15_L120:
       mov       rdi,rsi
       jmp       short M15_L122
M15_L121:
       mov       rsi,rbx
       mov       rdi,offset MT_System.RuntimeType+IGenericCacheEntry<System.RuntimeType+BoxCache>
       call      qword ptr [7BC8768FF630]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
       mov       rdi,rax
M15_L122:
       mov       rsi,rbx
       mov       rdx,r15
       cmp       [rdi],edi
       call      qword ptr [7BC8775BCFD8]
       mov       rbx,rax
       mov       r12,[rbp-0C8]
       jmp       near ptr M15_L102
M15_L123:
       mov       ebx,[rbp-5C]
       cmp       ebx,[rbp-108]
       jae       near ptr M15_L181
       lea       r13,[rbp-38]
       mov       r14,[rbp-138]
       add       r13,r14
       mov       [rbp-1B0],r13
       mov       rsi,[rbp-68]
       mov       rdi,[r12+18]
       test      rsi,rsi
       je        near ptr M15_L128
       mov       rax,[rsi]
       cmp       rax,rdi
       je        near ptr M15_L128
       mov       rcx,7BA915000038
       mov       rcx,[rcx]
       add       rcx,10
       rorx      rdx,rax,20
       xor       rdx,rdi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rcx]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M15_L124:
       lea       r9d,[rdx+1]
       movsxd    r9,r9d
       lea       r9,[r9+r9*2]
       lea       r9,[rcx+r9*8]
       mov       r10d,[r9]
       and       r10d,0FFFFFFFE
       cmp       [r9+8],rax
       jne       short M15_L125
       mov       r11,rdi
       xor       r11,[r9+10]
       cmp       r11,1
       jbe       near ptr M15_L137
M15_L125:
       test      r10d,r10d
       je        short M15_L126
       inc       r8d
       add       edx,r8d
       and       edx,[rcx+4]
       cmp       r8d,8
       jl        short M15_L124
M15_L126:
       mov       r11d,2
M15_L127:
       cmp       r11d,1
       je        short M15_L128
       test      r11d,r11d
       jne       near ptr M15_L138
       xor       esi,esi
M15_L128:
       test      rsi,rsi
       setne     dil
       movzx     edi,dil
       test      edi,edi
       je        near ptr M15_L140
       mov       rdi,[r12+18]
       test      dil,2
       jne       near ptr M15_L139
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M15_L129:
       test      edi,edi
       je        near ptr M15_L135
       mov       rax,[rbp-68]
       mov       [rbp-1F8],rax
       mov       rcx,[r12+18]
       mov       [rbp-120],rcx
       xor       edi,edi
       mov       [rbp-0B0],rdi
       mov       rdi,rcx
       lea       rsi,[rbp-0B0]
       mov       rdx,7BC876555668
       mov       [rbp-0F0],rdx
       lea       rdx,[M15_L130]
       mov       [rbp-0E0],rdx
       lea       rdx,[rbp-100]
       mov       r8,[rbp-0C8]
       mov       [r8+8],rdx
       mov       byte ptr [r8+4],0
       mov       rax,7BC8F4B09150
       call      rax
M15_L130:
       mov       r12,[rbp-0C8]
       mov       byte ptr [r12+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M15_L131
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M15_L131:
       mov       rdi,[rbp-0F8]
       mov       [r12+8],rdi
       mov       r13,[rbp-0B0]
       xor       edi,edi
       mov       [rbp-0B0],rdi
       cmp       [r13],r13b
       lea       rdi,[r13+8]
       mov       rsi,[rbp-120]
       mov       rdx,[rbp-1F8]
       call      qword ptr [7BC876515890]
       mov       [rbp-68],r13
M15_L132:
       mov       eax,1
       jmp       short M15_L136
M15_L133:
       mov       [rbp-148],r8
M15_L134:
       mov       eax,[rbp-0A4]
       cmp       eax,1
       je        near ptr M15_L169
       cmp       eax,2
       je        near ptr M15_L172
M15_L135:
       xor       eax,eax
M15_L136:
       mov       r13,[rbp-1B0]
       mov       [r13],al
       mov       esi,ebx
       mov       r8,r14
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M15_L54
M15_L137:
       cmp       r10d,[r9]
       jne       near ptr M15_L126
       jmp       near ptr M15_L127
M15_L138:
       call      qword ptr [7BC87651F7F8]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M15_L128
M15_L139:
       xor       edi,edi
       jmp       near ptr M15_L129
M15_L140:
       mov       byte ptr [rbp-0A0],0
       lea       rdx,[rbp-0A0]
       lea       rsi,[rbp-68]
       mov       rdi,r12
       call      qword ptr [7BC8775BD668]
       test      eax,eax
       je        near ptr M15_L142
       mov       [rbp-0A4],eax
       cmp       eax,1
       jne       near ptr M15_L134
       test      dword ptr [rbp-2C],10000
       jne       near ptr M15_L134
       cmp       qword ptr [rbp-148],0
       je        near ptr M15_L134
       call      qword ptr [7BC8775261D8]; System.Type.get_DefaultBinder()
       mov       r8,[rbp-148]
       cmp       rax,r8
       je        near ptr M15_L133
       mov       rdi,r8
       mov       rsi,[rbp-68]
       mov       rdx,r12
       mov       rcx,[rbp-158]
       mov       [rbp-148],r8
       mov       rax,[r8]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-68],rax
       mov       rdi,r12
       mov       rsi,[rbp-68]
       call      qword ptr [7BC87564A480]; Precode of System.RuntimeType.IsInstanceOfType(System.Object)
       test      eax,eax
       je        short M15_L141
       mov       rdi,r12
       call      qword ptr [7BC8768FD5D8]; System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        near ptr M15_L132
       mov       rdi,[rbp-68]
       mov       rsi,r12
       call      qword ptr [7BC8775BD650]
       mov       [rbp-68],rax
       jmp       near ptr M15_L132
M15_L141:
       lea       rdx,[rbp-0A0]
       lea       rsi,[rbp-68]
       mov       rdi,r12
       call      qword ptr [7BC8775BD668]
       mov       edi,eax
       test      edi,edi
       mov       [rbp-0A4],edi
       jne       near ptr M15_L134
M15_L142:
       movzx     eax,byte ptr [rbp-0A0]
       jmp       near ptr M15_L136
M15_L143:
       mov       esi,[rbp-5C]
       mov       r8,[rbp-138]
       jmp       near ptr M15_L54
M15_L144:
       mov       rdi,rbx
       call      qword ptr [7BC8775BCD50]
       int       3
M15_L145:
       mov       [rbp-140],r14
       mov       rdi,r14
       mov       rsi,rbx
       call      qword ptr [7BC876E97888]; System.Reflection.MethodInvokerCommon.ValidateInvokeTarget(System.Object, System.Reflection.MethodBase)
       mov       r14,[rbp-140]
       jmp       near ptr M15_L05
M15_L146:
       xor       ecx,ecx
       mov       [rbp-30],ecx
       mov       ecx,[rbp-30]
       jmp       near ptr M15_L06
M15_L147:
       call      qword ptr [7BC8775BCD68]
       int       3
M15_L148:
       mov       r12,[rbp-158]
       mov       r13,[rbp-148]
       cmp       qword ptr [rbx+48],0
       jne       near ptr M15_L180
       jmp       near ptr M15_L179
       cmp       qword ptr [rbx+48],0
       jne       short M15_L149
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,r13
       mov       rsi,rbx
       call      qword ptr [7BC8768FD260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
M15_L149:
       mov       rdi,[rbx+48]
       mov       rsi,r14
       mov       edx,[rbp-2C]
       cmp       [rdi],edi
       call      qword ptr [7BC8775BCD80]
       mov       r13,rax
       jmp       near ptr M15_L28
       mov       r12,[rbp-158]
       mov       r13,[rbp-148]
       cmp       qword ptr [rbx+48],0
       jne       short M15_L150
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-178],rax
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [7BC8768FD260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-178]
       call      CORINFO_HELP_ASSIGN_REF
M15_L150:
       mov       rdi,[rbx+48]
       mov       rsi,r14
       mov       edx,[rbp-2C]
       mov       rcx,r13
       mov       r8,r15
       mov       r9,r12
       cmp       [rdi],edi
       call      qword ptr [7BC8775BCD98]
       mov       r13,rax
       jmp       near ptr M15_L28
M15_L151:
       call      qword ptr [7BC8768F7C00]
       int       3
M15_L152:
       movzx     ecx,byte ptr [rbx+44]
       mov       rdx,[rbx+30]
       lea       rsi,[rbx+10]
       lea       rdi,[rbx+38]
       mov       r8d,1
       call      qword ptr [7BC8768FD4D0]; System.Reflection.MethodInvokerCommon.DetermineStrategy_ObjSpanArgs(InvokerStrategy ByRef, InvokeFunc_ObjSpanArgs ByRef, System.Reflection.MethodBase, Boolean, Boolean)
       jmp       near ptr M15_L11
M15_L153:
       mov       rdi,offset MT_System.DBNull
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M15_L56
M15_L154:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M15_L38
M15_L155:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M15_L70
M15_L156:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M15_L41
M15_L157:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M15_L42
M15_L158:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M15_L45
M15_L159:
       mov       r14,[rbp-140]
       jmp       near ptr M15_L92
M15_L160:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M15_L94
M15_L161:
       mov       rdi,rax
       and       rdi,0FFFFFFFFFFFFFFFD
       add       rdi,8
       mov       rbx,[rdi]
       jmp       near ptr M15_L105
M15_L162:
       mov       rdi,rax
       call      qword ptr [7BC876515C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       mov       rbx,rax
       jmp       near ptr M15_L106
M15_L163:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7BC8775BD680]
       mov       r15,rax
       mov       edi,1A4EC
       mov       rsi,7BC875644000
       call      qword ptr [7BC87651EF40]
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,r14
       call      qword ptr [7BC876E9E190]
       mov       rdi,r14
       call      CORINFO_HELP_THROW
       int       3
M15_L164:
       mov       rdi,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7BC8775BCC00]
       mov       rdx,rax
       mov       rdi,rbx
       xor       esi,esi
       call      qword ptr [7BC8775BCC18]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M15_L165:
       mov       rdi,7BC8F08023B8
       call      qword ptr [7BC8775BD698]
       mov       rbx,rax
       mov       rdi,[rbp-68]
       test      rdi,rdi
       jne       short M15_L166
       xor       r14d,r14d
       jmp       short M15_L167
M15_L166:
       call      qword ptr [7BC8768FD590]; System.Object.GetType()
       mov       r14,rax
M15_L167:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,rbx
       mov       rsi,r14
       mov       rdx,r15
       call      qword ptr [7BC8768FF750]
       mov       rsi,rax
       mov       rdi,r13
       call      qword ptr [7BC8768FF768]
       mov       rdi,r13
       call      CORINFO_HELP_THROW
       int       3
M15_L168:
       mov       rdi,offset MT_System.NotSupportedException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7BC8775BD6B0]
       mov       rsi,rax
       mov       rdi,r13
       call      qword ptr [7BC87651EF70]
       mov       rdi,r13
       call      CORINFO_HELP_THROW
       int       3
M15_L169:
       mov       rdi,7BC8F08023B8
       call      qword ptr [7BC8775BD698]
       mov       rbx,rax
       mov       rdi,[rbp-68]
       test      rdi,rdi
       jne       short M15_L170
       xor       r15d,r15d
       jmp       short M15_L171
M15_L170:
       call      qword ptr [7BC8768FD590]; System.Object.GetType()
       mov       r15,rax
M15_L171:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdi,rbx
       mov       rsi,r15
       mov       rdx,r12
       call      qword ptr [7BC8768FF750]
       mov       rsi,rax
       mov       rdi,r14
       call      qword ptr [7BC8768FF768]
       mov       rdi,r14
       call      CORINFO_HELP_THROW
       int       3
M15_L172:
       mov       rdi,offset MT_System.NotSupportedException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [7BC8775BD6B0]
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7BC87651EF70]
       mov       rdi,r15
       call      CORINFO_HELP_THROW
       int       3
M15_L173:
       lea       rdx,[rbp-58]
       mov       ecx,[rbp-104]
       mov       rdi,rbx
       mov       rsi,r14
       mov       r8d,[rbp-2C]
       call      qword ptr [7BC8768FD5F0]; System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(System.Object, System.Span`1<System.Object>, System.Reflection.BindingFlags)
       mov       r13,rax
       jmp       near ptr M15_L14
M15_L174:
       mov       rdi,[rdx]
       mov       rsi,rdi
       mov       edi,[rsi]
       and       edi,0F0000
       cmp       edi,50000
       jne       short M15_L177
       lea       rdi,[rdx+8]
       mov       rdx,rdi
       mov       [rbp-200],rdx
       cmp       byte ptr [rdx],0
       je        short M15_L175
       mov       [rbp-0C0],rsi
       mov       rdi,rsi
       call      00007BC8F4A850C0
       mov       rdi,rax
       mov       rsi,[rbp-0C0]
       mov       esi,[rsi+38]
       add       rsi,[rbp-200]
       call      qword ptr [7BC8770A5BA8]; System.Runtime.CompilerServices.CastHelpers.Box(System.Runtime.CompilerServices.MethodTable*, Byte ByRef)
       mov       rdx,rax
       jmp       short M15_L176
M15_L175:
       xor       edx,edx
M15_L176:
       jmp       near ptr M15_L22
M15_L177:
       jmp       near ptr M15_L22
M15_L178:
       xor       edx,edx
       jmp       near ptr M15_L22
M15_L179:
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-208],rax
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [7BC8768FD260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-208]
       call      CORINFO_HELP_ASSIGN_REF
M15_L180:
       mov       rdi,[rbx+48]
       mov       rsi,r14
       mov       edx,[rbp-2C]
       mov       rcx,r13
       mov       r8,r15
       mov       r9,r12
       cmp       [rdi],edi
       call      qword ptr [7BC8775BCDB0]
       mov       r13,rax
       jmp       near ptr M15_L28
M15_L181:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       push      rax
       vzeroupper
       mov       rsi,rdi
       mov       rdi,offset MT_System.Exception
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M15_L182
       xor       eax,eax
       jmp       short M15_L183
M15_L182:
       mov       [rbp-1A0],rax
       test      dword ptr [rbp-2C],2000000
       sete      al
       movzx     eax,al
M15_L183:
       add       rsp,8
       ret
       push      rax
       vzeroupper
       mov       rdi,offset MT_System.Reflection.TargetInvocationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdi,rbx
       mov       rsi,[rbp-1A0]
       call      qword ptr [7BC8775BD008]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 7067
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       push      rbp
       mov       rbp,rsp
       test      rsi,rsi
       je        short M16_L00
       cmp       [rsi],rdi
       jne       short M16_L01
M16_L00:
       mov       rax,rsi
       pop       rbp
       ret
M16_L01:
       pop       rbp
       jmp       qword ptr [7BC8768F4B28]; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
; Total bytes of code 26
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c.<GetResolved>b__8_0(System.Type)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdi
       mov       [rbp-10],rsi
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-18],rax
       mov       rdi,[rbp-18]
       call      qword ptr [7BC8770A7948]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache..ctor()
       mov       rax,[rbp-18]
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 63
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      r15
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       r15,rdx
       test      rsi,rsi
       je        short M18_L00
       lea       rdi,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],r15
       add       rsp,8
       pop       rbx
       pop       r15
       ret
M18_L00:
       call      qword ptr [7BC8775BC258]
       int       3
; Total bytes of code 43
```
```assembly
; System.Runtime.CompilerServices.ConditionalWeakTable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAddLocked(System.__Canon, System.__Canon)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rdi
       mov       r15,rsi
       mov       r14,rdx
       mov       rdi,[rbx+8]
       mov       [rbp-38],rdi
       xor       eax,eax
       mov       [rbp-24],eax
       test      rdi,rdi
       je        near ptr M19_L03
       call      qword ptr [7BC876173050]
       test      eax,eax
       jne       short M19_L00
       mov       rdi,[rbp-38]
       call      qword ptr [7BC876173060]; Precode of System.Threading.Monitor.Enter_Slowpath(System.Object)
M19_L00:
       mov       dword ptr [rbp-24],1
       mov       rdi,[rbx+10]
       cmp       [rdi],dil
       lea       rdx,[rbp-30]
       mov       rsi,r15
       call      qword ptr [7BC87617EB48]; Precode of System.Runtime.CompilerServices.ConditionalWeakTable`2+Container[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].FindEntry(System.__Canon, System.Object ByRef)
       mov       r13,[rbp-30]
       cmp       eax,0FFFFFFFF
       setne     dil
       movzx     edi,dil
       xor       eax,eax
       mov       [rbp-30],rax
       test      edi,edi
       jne       short M19_L02
       mov       r13,[rbx+10]
       mov       edi,[r13+28]
       mov       rax,[r13+18]
       cmp       edi,[rax+8]
       jl        short M19_L01
       mov       rdi,r13
       call      qword ptr [7BC87617EB78]
       mov       r13,rax
       lea       rdi,[rbx+10]
       mov       rsi,r13
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
M19_L01:
       mov       rdi,r13
       mov       rsi,r15
       mov       rdx,r14
       cmp       [rdi],edi
       call      qword ptr [7BC87617EB30]; Precode of System.Runtime.CompilerServices.ConditionalWeakTable`2+Container[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].CreateEntryNoResize(System.__Canon, System.__Canon)
       jmp       short M19_L04
M19_L02:
       mov       r14,r13
       jmp       short M19_L04
M19_L03:
       xor       edi,edi
       call      qword ptr [7BC87616DAD0]
       int       3
M19_L04:
       mov       rdi,[rbp-38]
       call      qword ptr [7BC8761730A8]; Precode of System.Threading.Monitor.Exit(System.Object)
       mov       rax,r14
       add       rsp,20
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
       push      rax
       cmp       dword ptr [rbp-24],0
       je        short M19_L05
       mov       rdi,[rbp-38]
       call      qword ptr [7BC8761730A8]; Precode of System.Threading.Monitor.Exit(System.Object)
M19_L05:
       nop
       add       rsp,8
       ret
; Total bytes of code 250
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rdi+20]
       mov       rax,[rax-18]
       mov       rcx,rax
       test      cl,1
       jne       short M20_L00
       ret
M20_L00:
       jmp       qword ptr [7BC876515C20]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-90],rdi
       lea       rsi,[rbp-30]
       mov       [rbp-98],rsi
       lea       rdi,[rbp-88]
       call      qword ptr [7BC87615D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-90]
       mov       rsi,[rbp-98]
       call      qword ptr [rax]
       lea       rdi,[rbp-88]
       call      qword ptr [7BC87615D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-30]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 114
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rbp
       push      r15
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+20]
       mov       [rbp-18],rdi
       mov       rbx,rsi
       call      qword ptr [7BC876161B58]
       mov       r15,rax
       mov       rdi,rax
       call      qword ptr [7BC87615D148]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [7BC87616C0B0]
       mov       rcx,rax
       test      rcx,rcx
       je        short M22_L00
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M22_L00
       mov       rsi,rax
       call      qword ptr [7BC87615D180]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M22_L00:
       mov       rax,rcx
       add       rsp,10
       pop       rbx
       pop       r15
       pop       rbp
       ret
; Total bytes of code 95
```
```assembly
; System.String.Split(Char, System.StringSplitOptions)
       push      rax
       mov       [rsp+4],esi
       mov       r8d,edx
       lea       rsi,[rsp+4]
       mov       edx,1
       mov       ecx,7FFFFFFF
       call      qword ptr [7BC87616D608]
       nop
       add       rsp,8
       ret
; Total bytes of code 35
```
```assembly
; System.String.IsNullOrWhiteSpace(System.String)
       push      rbp
       mov       rbp,rsp
       test      rdi,rdi
       je        near ptr M24_L04
       mov       eax,[rdi+8]
       mov       ecx,0C
       inc       eax
M24_L00:
       dec       eax
       je        near ptr M24_L04
       movzx     edx,word ptr [rdi+rcx]
       cmp       edx,100
       jge       short M24_L02
       mov       edx,edx
       mov       rsi,7BC875711DC8
       test      byte ptr [rsi+rdx],80
       jne       short M24_L03
M24_L01:
       xor       eax,eax
       pop       rbp
       ret
M24_L02:
       mov       esi,edx
       shr       esi,9
       mov       r8,7BC8757124B0
       movzx     esi,byte ptr [r8+rsi]
       shl       esi,6
       mov       r8d,edx
       shr       r8d,3
       and       r8d,3E
       add       esi,r8d
       mov       r8,7BC87570FFE8
       movzx     esi,word ptr [r8+rsi]
       shl       esi,4
       and       edx,0F
       add       edx,esi
       mov       rsi,7BC875718220
       movzx     edx,byte ptr [rsi+rdx]
       mov       rsi,7BC875720BA0
       cmp       byte ptr [rsi+rdx],0
       jge       short M24_L01
M24_L03:
       add       rcx,2
       jmp       near ptr M24_L00
M24_L04:
       mov       eax,1
       pop       rbp
       ret
; Total bytes of code 171
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      rbx
       mov       rbx,rdi
       mov       r15,rdx
       mov       r14,rcx
       lea       rdi,[rbx+8]
       mov       rsi,rbx
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],r14
       mov       [rbx+20],r15
       pop       rbx
       pop       r14
       pop       r15
       ret
; Total bytes of code 41
```
```assembly
; System.Linq.Enumerable.Any[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       mov       [rbp-30],rdi
       mov       r15,rdi
       mov       r14,rsi
       mov       rbx,rdx
       test      r14,r14
       je        near ptr M26_L08
       test      rbx,rbx
       je        near ptr M26_L09
       mov       rdi,r15
       call      qword ptr [7BC876714D38]
       mov       r13,rax
       mov       r12,[r14]
       mov       rdi,r13
       call      qword ptr [7BC876714CA8]
       cmp       r12,rax
       je        near ptr M26_L03
       mov       r12,[r14]
       mov       rdi,r13
       call      qword ptr [7BC8767148A0]
       cmp       r12,rax
       je        short M26_L02
       mov       rdi,r15
       call      qword ptr [7BC876715558]
       mov       rdi,r14
       mov       r11,rax
       call      qword ptr [rax]
       mov       [rbp-40],rax
M26_L00:
       mov       rdi,rax
       lea       r11,[System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)]
       call      qword ptr [r11]
       test      eax,eax
       je        short M26_L01
       mov       rdi,r15
       call      qword ptr [7BC876715560]
       mov       rdi,[rbp-40]
       mov       r11,rax
       call      qword ptr [rax]
       mov       rsi,rax
       mov       rdi,[rbx+8]
       call      qword ptr [rbx+18]
       test      eax,eax
       mov       rax,[rbp-40]
       je        short M26_L00
       mov       dword ptr [rbp-34],1
       call      M26_L10
       nop
       mov       eax,[rbp-34]
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M26_L01:
       mov       rdi,[rbp-40]
       lea       r11,[System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)]
       call      qword ptr [r11]
       jmp       short M26_L06
M26_L02:
       mov       rdi,r13
       call      qword ptr [7BC876714F08]
       mov       rdi,rax
       mov       rsi,r14
       call      qword ptr [7BC876715E40]
       mov       r14,rax
       mov       r15d,edx
       mov       rdi,r13
       call      qword ptr [7BC876714898]
       mov       rdi,rax
       mov       rsi,r14
       mov       edx,r15d
       call      qword ptr [7BC876715C20]
       mov       r15,rax
       jmp       short M26_L04
M26_L03:
       mov       rdi,r13
       call      qword ptr [7BC876714890]
       mov       rdi,rax
       mov       rsi,r14
       call      qword ptr [7BC876715BC8]; Precode of System.ReadOnlySpan`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       mov       r15,rax
M26_L04:
       mov       r14d,edx
       test      r14d,r14d
       jle       short M26_L06
       xor       r13d,r13d
M26_L05:
       mov       rsi,[r15+r13]
       mov       rdi,[rbx+8]
       call      qword ptr [rbx+18]
       test      eax,eax
       jne       short M26_L07
       add       r13,8
       dec       r14d
       jne       short M26_L05
M26_L06:
       xor       eax,eax
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M26_L07:
       mov       eax,1
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M26_L08:
       mov       edi,11
       call      qword ptr [7BC876716150]
       int       3
M26_L09:
       mov       edi,0C
       call      qword ptr [7BC876716150]
       int       3
M26_L10:
       push      rax
       mov       rax,[rbp-40]
       test      rax,rax
       je        short M26_L11
       mov       rdi,rax
       lea       r11,[System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)]
       call      qword ptr [r11]
M26_L11:
       nop
       add       rsp,8
       ret
; Total bytes of code 426
```
```assembly
; System.String.Concat(System.String, System.String, System.String)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       push      rax
       lea       rbp,[rsp+30]
       mov       r15,rdi
       mov       r14,rsi
       mov       rbx,rdx
       test      r15,r15
       je        near ptr M27_L02
       mov       r13d,[r15+8]
       test      r13d,r13d
       je        near ptr M27_L02
       test      r14,r14
       je        near ptr M27_L01
       mov       r12d,[r14+8]
       test      r12d,r12d
       je        near ptr M27_L01
       test      rbx,rbx
       je        short M27_L00
       cmp       dword ptr [rbx+8],0
       je        short M27_L00
       mov       edi,r13d
       mov       eax,r12d
       add       rdi,rax
       mov       eax,[rbx+8]
       add       rdi,rax
       cmp       rdi,7FFFFFFF
       jg        near ptr M27_L03
       movsxd    rdi,edi
       call      qword ptr [7BC87616D318]; Precode of System.String.FastAllocateString(IntPtr)
       mov       [rbp-30],rax
       mov       rdi,rax
       mov       rdx,r15
       xor       esi,esi
       call      qword ptr [7BC87616D488]; Precode of System.String.CopyStringContent(System.String, Int32, System.String)
       mov       esi,r13d
       mov       rdi,[rbp-30]
       mov       rdx,r14
       call      qword ptr [7BC87616D488]; Precode of System.String.CopyStringContent(System.String, Int32, System.String)
       lea       esi,[r12+r13]
       mov       rdi,[rbp-30]
       mov       rdx,rbx
       call      qword ptr [7BC87616D488]; Precode of System.String.CopyStringContent(System.String, Int32, System.String)
       mov       rax,[rbp-30]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M27_L00:
       mov       rsi,r14
       mov       rdi,r15
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M27_L01:
       mov       rsi,rbx
       mov       rdi,r15
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M27_L02:
       mov       rsi,rbx
       mov       rdi,r14
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M27_L03:
       call      qword ptr [7BC876170B00]
       int       3
; Total bytes of code 284
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       push      rbx
       sub       rsp,10
       mov       [rsp+8],rdi
       mov       rbx,rdi
       mov       rdi,[rbx]
       call      qword ptr [7BC87615FD68]
       mov       rdi,rax
       call      qword ptr [7BC87615D190]; Precode of System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rsi,[rax]
       lea       rdi,[rbx+8]
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,10
       pop       rbx
       ret
; Total bytes of code 51
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver.ResolveProperty(System.Type, System.String, System.String)
       push      rbp
       sub       rsp,240
       lea       rbp,[rsp+240]
       xor       eax,eax
       mov       [rbp-238],rax
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-230],xmm8
       mov       rax,0FFFFFFFFFFFFFE20
M29_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm8
       vmovdqa   xmmword ptr [rbp+rax-30],xmm8
       vmovdqa   xmmword ptr [rbp+rax-20],xmm8
       add       rax,30
       jne       short M29_L00
       mov       [rbp-30],rdi
       mov       [rbp-38],rsi
       mov       [rbp-40],rdx
       mov       dword ptr [rbp-1B8],3E8
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_0
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0F8],rax
       mov       rdi,[rbp-0F8]
       call      qword ptr [7BC8770A7F30]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_0..ctor()
       mov       rax,[rbp-0F8]
       mov       [rbp-48],rax
       mov       rax,[rbp-48]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       call      qword ptr [7BC876E96D90]; System.Type.get_IsInterface()
       test      eax,eax
       je        near ptr M29_L01
       mov       rdi,offset MT_System.Type[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-180],rax
       mov       rdi,[rbp-180]
       mov       rdx,[rbp-30]
       xor       esi,esi
       call      qword ptr [7BC8765157A0]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rax,[rbp-30]
       mov       [rbp-188],rax
       mov       rdi,[rbp-188]
       mov       rsi,7BC8770DA0C8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-188]
       mov       rax,[rbp-188]
       mov       rax,[rax]
       mov       rax,[rax+98]
       call      qword ptr [rax+38]
       mov       [rbp-1C0],rax
       mov       rdx,[rbp-1C0]
       mov       rsi,[rbp-180]
       mov       rdi,7BC8770D9F28
       call      qword ptr [7BC876E9EA00]; System.Linq.Enumerable.Concat[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-1C8],rax
       mov       rsi,[rbp-1C8]
       mov       rdi,7BC8770D9FB0
       call      qword ptr [7BC876E9EA30]; System.Linq.Enumerable.Distinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-50],rax
       jmp       near ptr M29_L05
M29_L01:
       mov       rdi,offset MT_System.Collections.Generic.List<System.Type>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-100],rax
       mov       rdi,[rbp-100]
       call      qword ptr [7BC876E9E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-100]
       mov       [rbp-68],rax
       mov       rax,[rbp-30]
       mov       [rbp-70],rax
       jmp       short M29_L03
M29_L02:
       mov       rdi,7BC8770DA1D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,[rbp-68]
       mov       rsi,[rbp-70]
       cmp       [rdi],edi
       call      qword ptr [7BC8766069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       mov       rax,[rbp-70]
       mov       [rbp-190],rax
       mov       rdi,[rbp-190]
       mov       rsi,7BC8770DA1D8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-190]
       mov       rax,[rbp-190]
       mov       rax,[rax]
       mov       rax,[rax+98]
       call      qword ptr [rax+20]
       mov       [rbp-70],rax
M29_L03:
       mov       eax,[rbp-1B8]
       dec       eax
       mov       [rbp-1B8],eax
       cmp       dword ptr [rbp-1B8],0
       jg        short M29_L04
       lea       rdi,[rbp-1B8]
       mov       esi,50
       call      CORINFO_HELP_PATCHPOINT
M29_L04:
       cmp       qword ptr [rbp-70],0
       jne       near ptr M29_L02
       mov       rdi,7BC8770DA2E0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-50],rax
M29_L05:
       mov       rax,7BA9150009E0
       mov       rax,[rax]
       mov       [rbp-108],rax
       mov       rax,[rbp-50]
       mov       [rbp-110],rax
       mov       rax,[rbp-108]
       mov       [rbp-118],rax
       cmp       qword ptr [rbp-108],0
       jne       short M29_L06
       mov       rdi,7BC8770DA2E4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,offset MT_System.Func<System.Type, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo>>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-178],rax
       mov       rax,7BA9150009D0
       mov       rsi,[rax]
       mov       rdi,[rbp-178]
       mov       rdx,offset Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c.<ResolveProperty>b__12_0(System.Type)
       call      qword ptr [7BC876516E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rsi,[rbp-178]
       mov       rdi,7BA9150009E0
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-178]
       mov       [rbp-118],rax
M29_L06:
       mov       rdi,offset MT_System.Func<System.Reflection.PropertyInfo, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-120],rax
       mov       rdx,[rbp-118]
       mov       rsi,[rbp-110]
       mov       rdi,7BC8770D9D08
       call      qword ptr [7BC8770A7E40]; System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)
       mov       [rbp-128],rax
       mov       rdi,[rbp-120]
       mov       rsi,[rbp-48]
       mov       rdx,offset Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_0.<ResolveProperty>b__1(System.Reflection.PropertyInfo)
       call      qword ptr [7BC876516E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,offset MT_System.Collections.Generic.List<System.Reflection.PropertyInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-130],rax
       mov       rdx,[rbp-120]
       mov       rsi,[rbp-128]
       mov       rdi,7BC8770064E0
       call      qword ptr [7BC876E9CCA8]; System.Linq.Enumerable.Where[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       mov       [rbp-1D0],rax
       mov       rsi,[rbp-1D0]
       mov       rdi,7BC8770D9D90
       call      qword ptr [7BC876E9EA30]; System.Linq.Enumerable.Distinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-1D8],rax
       mov       rsi,[rbp-1D8]
       mov       rdi,7BC8770D9E18
       call      qword ptr [7BC876E9EAC0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-138],rax
       mov       rdi,[rbp-130]
       call      qword ptr [7BC876E9E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-130]
       mov       [rbp-58],rax
       mov       rax,[rbp-138]
       mov       [rbp-78],rax
       xor       eax,eax
       mov       [rbp-7C],eax
       jmp       near ptr M29_L12
M29_L07:
       mov       rax,[rbp-78]
       mov       ecx,[rbp-7C]
       cmp       ecx,[rax+8]
       jae       near ptr M29_L19
       mov       edx,ecx
       lea       rax,[rax+rdx*8+10]
       mov       rax,[rax]
       mov       [rbp-88],rax
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_1
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-140],rax
       mov       rdi,[rbp-140]
       call      qword ptr [7BC8770A7F78]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_1..ctor()
       mov       rax,[rbp-140]
       mov       [rbp-90],rax
       mov       rax,[rbp-88]
       mov       [rbp-198],rax
       mov       rdi,[rbp-198]
       mov       rsi,7BC8770DA2E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-198]
       mov       rax,[rbp-198]
       mov       rax,[rax]
       mov       rax,[rax+58]
       call      qword ptr [rax]
       mov       [rbp-98],rax
       mov       rax,[rbp-90]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-98],0
       je        short M29_L08
       mov       rdi,[rbp-98]
       cmp       [rdi],edi
       call      qword ptr [7BC8770A7F90]; System.Reflection.MethodBase.get_IsVirtual()
       test      eax,eax
       jne       short M29_L09
       mov       rdi,7BC8770DA3F0
       call      CORINFO_HELP_COUNTPROFILE32
M29_L08:
       mov       rax,[rbp-148]
       mov       [rbp-150],rax
       mov       rax,[rbp-98]
       mov       [rbp-158],rax
       jmp       short M29_L10
M29_L09:
       mov       rdi,7BC8770DA3F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-150],rax
       mov       rax,[rbp-98]
       mov       [rbp-1A0],rax
       mov       rdi,[rbp-1A0]
       mov       rsi,7BC8770DA3F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-1A0]
       mov       rax,[rbp-1A0]
       mov       rax,[rax]
       mov       rax,[rax+68]
       call      qword ptr [rax]
       mov       [rbp-158],rax
M29_L10:
       mov       rax,[rbp-150]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-158]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Func<System.Reflection.PropertyInfo, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-160],rax
       mov       rdi,[rbp-160]
       mov       rsi,[rbp-90]
       mov       rdx,7BC8770A3F18
       call      qword ptr [7BC876516E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-160]
       mov       rsi,[rbp-58]
       mov       rdi,7BC8770D9EA0
       call      qword ptr [7BC8770A7AC8]; System.Linq.Enumerable.Any[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       test      eax,eax
       jne       short M29_L11
       mov       rdi,7BC8770DA500
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,[rbp-58]
       mov       rsi,[rbp-88]
       cmp       [rdi],edi
       call      qword ptr [7BC8766069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M29_L11:
       mov       rdi,7BC8770DA504
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-7C]
       inc       eax
       mov       [rbp-7C],eax
M29_L12:
       mov       eax,[rbp-1B8]
       dec       eax
       mov       [rbp-1B8],eax
       cmp       dword ptr [rbp-1B8],0
       jg        short M29_L13
       lea       rdi,[rbp-1B8]
       mov       esi,0FD
       call      CORINFO_HELP_PATCHPOINT
M29_L13:
       mov       rax,[rbp-78]
       mov       eax,[rax+8]
       cmp       eax,[rbp-7C]
       jg        near ptr M29_L07
       mov       rdi,[rbp-58]
       cmp       [rdi],edi
       call      qword ptr [7BC876606988]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Count()
       cmp       eax,1
       je        near ptr M29_L14
       lea       rdi,[rbp-0C0]
       mov       esi,48
       mov       edx,3
       call      qword ptr [7BC876517990]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       mov       edi,28F
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-1E0],rax
       mov       rsi,[rbp-1E0]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0C0]
       mov       rsi,[rbp-40]
       call      qword ptr [7BC8768FE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,4A5
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-1E8],rax
       mov       rsi,[rbp-1E8]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rax,[rbp-48]
       mov       rsi,[rax+8]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7BC8768FE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,509
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-1F0],rax
       mov       rsi,[rbp-1F0]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0C0]
       mov       rdx,[rbp-30]
       mov       rsi,7BC8770D1018
       call      qword ptr [7BC8768FE8F8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       mov       edi,289
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-1F8],rax
       mov       rsi,[rbp-1F8]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-170],rax
       lea       rdi,[rbp-0C0]
       call      qword ptr [7BC8765179C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       [rbp-200],rax
       mov       edi,32B
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-208],rax
       mov       rsi,[rbp-200]
       mov       rdx,[rbp-208]
       mov       rdi,[rbp-170]
       call      qword ptr [7BC876E9E190]
       mov       rdi,[rbp-170]
       call      CORINFO_HELP_THROW
       int       3
M29_L14:
       mov       rdi,[rbp-58]
       xor       esi,esi
       cmp       [rdi],edi
       call      qword ptr [7BC8766069B8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Item(Int32)
       mov       [rbp-60],rax
       mov       rax,[rbp-60]
       mov       [rbp-1A8],rax
       mov       rdi,[rbp-1A8]
       mov       rsi,7BC8770DA508
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-1A8]
       mov       rax,[rbp-1A8]
       mov       rax,[rax]
       mov       rax,[rax+50]
       call      qword ptr [rax+18]
       cmp       dword ptr [rax+8],0
       jne       near ptr M29_L15
       mov       rax,[rbp-60]
       mov       [rbp-1B0],rax
       mov       rdi,[rbp-1B0]
       mov       rsi,7BC8770DA610
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-1B0]
       mov       rax,[rbp-1B0]
       mov       rax,[rax]
       mov       rax,[rax+58]
       call      qword ptr [rax]
       mov       [rbp-0C8],rax
       cmp       qword ptr [rbp-0C8],0
       je        near ptr M29_L17
       mov       rdi,[rbp-0C8]
       cmp       [rdi],edi
       call      qword ptr [7BC8770AC000]; System.Reflection.MethodBase.get_IsPublic()
       test      eax,eax
       je        near ptr M29_L16
       mov       rdi,[rbp-0C8]
       cmp       [rdi],edi
       call      qword ptr [7BC8770AC018]; System.Reflection.MethodBase.get_IsStatic()
       test      eax,eax
       je        near ptr M29_L18
       mov       rdi,7BC8770DA718
       call      CORINFO_HELP_COUNTPROFILE32
M29_L15:
       lea       rdi,[rbp-0F0]
       mov       esi,47
       mov       edx,3
       call      qword ptr [7BC876517990]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       mov       edi,28F
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-210],rax
       mov       rsi,[rbp-210]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0F0]
       mov       rsi,[rbp-40]
       call      qword ptr [7BC8768FE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,517
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-218],rax
       mov       rsi,[rbp-218]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rax,[rbp-48]
       mov       rsi,[rax+8]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7BC8768FE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,509
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-220],rax
       mov       rsi,[rbp-220]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0F0]
       mov       rdx,[rbp-30]
       mov       rsi,7BC8770D1018
       call      qword ptr [7BC8768FE8F8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       mov       edi,289
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-228],rax
       mov       rsi,[rbp-228]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7BC8765179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-168],rax
       lea       rdi,[rbp-0F0]
       call      qword ptr [7BC8765179C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       [rbp-230],rax
       mov       edi,32B
       mov       rsi,7BC8770CE730
       call      qword ptr [7BC87651EF40]
       mov       [rbp-238],rax
       mov       rsi,[rbp-230]
       mov       rdx,[rbp-238]
       mov       rdi,[rbp-168]
       call      qword ptr [7BC876E9E190]
       mov       rdi,[rbp-168]
       call      CORINFO_HELP_THROW
       int       3
M29_L16:
       mov       rdi,7BC8770DA71C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M29_L15
M29_L17:
       mov       rdi,7BC8770DA720
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M29_L15
M29_L18:
       mov       rdi,7BC8770DA724
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-60]
       add       rsp,240
       pop       rbp
       ret
M29_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2646
```
```assembly
; System.Linq.Expressions.Expression.Parameter(System.Type, System.String)
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       mov       rdi,rbx
       mov       esi,1
       call      qword ptr [7BC8773AFA50]; Precode of System.Linq.Expressions.Expression.Validate(System.Type, Boolean)
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M30_L00
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       call      qword ptr [r11]
       mov       rbx,rax
M30_L00:
       mov       edx,r14d
       mov       rdi,rbx
       mov       rsi,r15
       lea       rax,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
; Total bytes of code 100
```
```assembly
; System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression, System.Type)
       lea       rax,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       xor       edx,edx
       jmp       qword ptr [rax]
; Total bytes of code 12
```
```assembly
; System.Linq.Expressions.Expression.Property(System.Linq.Expressions.Expression, System.Reflection.PropertyInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       r15,rdi
       mov       rbx,rsi
       mov       rsi,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       r14,[rsi]
       mov       rsi,r14
       mov       rdi,rbx
       call      qword ptr [7BC8773ADA98]; Precode of System.ArgumentNullException.ThrowIfNull(System.Object, System.String)
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       esi,1
       cmp       [rdi],edi
       call      qword ptr [r11]
       mov       r13,rax
       mov       rdi,r13
       xor       esi,esi
       call      qword ptr [7BC8773ADC50]; Precode of System.Reflection.MethodInfo.op_Equality(System.Reflection.MethodInfo, System.Reflection.MethodInfo)
       test      eax,eax
       jne       short M32_L00
       mov       rdi,r13
       call      qword ptr [7BC8773B1AE8]; Precode of System.Dynamic.Utils.TypeExtensions.GetParametersCached(System.Reflection.MethodBase)
       cmp       dword ptr [rax+8],0
       je        short M32_L01
       jmp       near ptr M32_L05
M32_L00:
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       esi,1
       call      qword ptr [r11]
       mov       r13,rax
       mov       rdi,r13
       xor       esi,esi
       call      qword ptr [7BC8773ADC50]; Precode of System.Reflection.MethodInfo.op_Equality(System.Reflection.MethodInfo, System.Reflection.MethodInfo)
       test      eax,eax
       jne       near ptr M32_L04
       mov       rdi,r13
       call      qword ptr [7BC8773B1AE8]; Precode of System.Dynamic.Utils.TypeExtensions.GetParametersCached(System.Reflection.MethodBase)
       cmp       dword ptr [rax+8],1
       jne       near ptr M32_L05
M32_L01:
       mov       rdi,r13
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       test      eax,eax
       jne       short M32_L02
       test      r15,r15
       je        near ptr M32_L07
       mov       rsi,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       rsi,[rsi]
       mov       rdi,r15
       mov       edx,0FFFFFFFF
       call      qword ptr [7BC8773B1A98]; Precode of System.Dynamic.Utils.ExpressionUtils.RequiresCanRead(System.Linq.Expressions.Expression, System.String, Int32)
       mov       rdi,r15
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       call      qword ptr [r11]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7BC8773B1B68]; Precode of System.Dynamic.Utils.TypeUtils.IsValidInstanceType(System.Reflection.MemberInfo, System.Type)
       test      eax,eax
       jne       short M32_L03
       jmp       near ptr M32_L08
M32_L02:
       test      r15,r15
       jne       short M32_L06
M32_L03:
       mov       rsi,r14
       mov       rdi,r13
       call      qword ptr [7BC8773AF2D0]; Precode of System.Linq.Expressions.Expression.ValidateMethodInfo(System.Reflection.MethodInfo, System.String)
       call      qword ptr [7BC8773A2DD8]
       mov       r14,rax
       lea       rdi,[r14+8]
       mov       rsi,r15
       call      qword ptr [7BC87739FD68]; CORINFO_HELP_ASSIGN_REF
       lea       rdi,[r14+10]
       mov       rsi,rbx
       call      qword ptr [7BC87739FD68]; CORINFO_HELP_ASSIGN_REF
       mov       rax,r14
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M32_L04:
       mov       rsi,r14
       mov       rdi,rbx
       call      qword ptr [7BC8773B0018]
       mov       rdi,rax
       call      qword ptr [7BC87739FD40]; CORINFO_HELP_THROW
       int       3
M32_L05:
       mov       rsi,r14
       mov       rdi,r13
       call      qword ptr [7BC8773B01E8]
       mov       rdi,rax
       call      qword ptr [7BC87739FD40]; CORINFO_HELP_THROW
       int       3
M32_L06:
       mov       rdi,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       rdi,[rdi]
       call      qword ptr [7BC8773AFE00]
       mov       rdi,rax
       call      qword ptr [7BC87739FD40]; CORINFO_HELP_THROW
       int       3
M32_L07:
       mov       rdi,r14
       call      qword ptr [7BC8773AFE00]
       mov       rdi,rax
       call      qword ptr [7BC87739FD40]; CORINFO_HELP_THROW
       int       3
M32_L08:
       mov       rdi,r15
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       call      qword ptr [r11]
       mov       rsi,rax
       mov       rdx,r14
       mov       rdi,rbx
       call      qword ptr [7BC8773B0040]
       mov       rdi,rax
       call      qword ptr [7BC87739FD40]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 435
```
```assembly
; System.Linq.Expressions.Expression.Lambda[[System.__Canon, System.Private.CoreLib]](System.Linq.Expressions.Expression, System.Linq.Expressions.ParameterExpression[])
       push      r15
       push      rbx
       push      rax
       mov       [rsp],rdi
       mov       rbx,rsi
       mov       r15,rdx
       call      qword ptr [7BC8773A2470]
       mov       rdi,rax
       call      qword ptr [7BC8773A2488]
       mov       rdi,rax
       mov       r8,r15
       mov       rsi,rbx
       lea       rax,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       xor       edx,edx
       xor       ecx,ecx
       add       rsp,8
       pop       rbx
       pop       r15
       jmp       qword ptr [rax]
; Total bytes of code 59
```
```assembly
; System.Linq.Expressions.Expression`1[[System.__Canon, System.Private.CoreLib]].Compile()
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       [rbp-20],rdi
       mov       rbx,rdi
       call      qword ptr [7BC8773ADC00]; Precode of System.Runtime.CompilerServices.RuntimeFeature.get_IsDynamicCodeSupported()
       test      eax,eax
       jne       short M34_L01
       call      qword ptr [7BC8773A34D0]
       mov       r15,rax
       mov       rdi,r15
       call      qword ptr [7BC8773B08A8]
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [7BC8773B08B0]
       mov       r15,rax
       cmp       [r15],r15b
       mov       rdi,[rbx]
       call      qword ptr [7BC8773A12C8]
       mov       r14,rax
       mov       rdi,r15
       xor       esi,esi
       call      qword ptr [7BC8773B0BD8]
       mov       rcx,rax
       test      rcx,rcx
       je        short M34_L00
       mov       rdi,r14
       cmp       [rcx],rdi
       je        short M34_L00
       mov       rsi,rax
       call      qword ptr [7BC87739FDB0]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M34_L00:
       mov       rax,rcx
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
M34_L01:
       mov       rdi,[rbx]
       call      qword ptr [7BC8773A12C8]
       mov       r15,rax
       mov       rdi,rbx
       call      qword ptr [7BC8773B1220]; Precode of System.Linq.Expressions.Compiler.LambdaCompiler.Compile(System.Linq.Expressions.LambdaExpression)
       mov       rcx,rax
       test      rcx,rcx
       je        short M34_L02
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M34_L02
       mov       rsi,rax
       call      qword ptr [7BC87739FDB0]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M34_L02:
       mov       rax,rcx
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 193
```
```assembly
; System.Nullable.GetUnderlyingType(System.Type)
       push      rbp
       push      r15
       push      rbx
       lea       rbp,[rsp+10]
       mov       rbx,rdi
       test      rbx,rbx
       je        short M35_L04
       mov       rdi,offset MT_System.RuntimeType
       cmp       [rbx],rdi
       jne       short M35_L06
       mov       rdi,[rbx+18]
       test      dil,2
       jne       short M35_L05
       mov       edi,[rdi]
       test      edi,80000000
       je        short M35_L00
       xor       eax,eax
       jmp       short M35_L01
M35_L00:
       test      dil,30
       setne     al
       movzx     eax,al
M35_L01:
       movzx     r15d,al
M35_L02:
       test      r15d,r15d
       jne       short M35_L07
M35_L03:
       xor       eax,eax
       pop       rbx
       pop       r15
       pop       rbp
       ret
M35_L04:
       mov       edi,1E1F
       mov       rsi,7BC875644000
       call      qword ptr [7BC87651EF40]
       mov       rdi,rax
       call      qword ptr [7BC8775B7FC0]
       int       3
M35_L05:
       xor       eax,eax
       jmp       short M35_L01
M35_L06:
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+60]
       call      qword ptr [rax+8]
       mov       r15d,eax
       jmp       short M35_L02
M35_L07:
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+60]
       call      qword ptr [rax+10]
       test      eax,eax
       jne       short M35_L03
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+68]
       call      qword ptr [rax+18]
       mov       rdi,7BC8F080A158
       cmp       rax,rdi
       jne       short M35_L03
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+68]
       call      qword ptr [rax+28]
       cmp       dword ptr [rax+8],0
       jbe       short M35_L08
       mov       rax,[rax+10]
       pop       rbx
       pop       r15
       pop       rbp
       ret
M35_L08:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 214
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].ToArray()
       push      r15
       push      r14
       push      rbx
       sub       rsp,10
       mov       [rsp+8],rdi
       mov       rbx,rdi
       mov       r15d,[rbx+10]
       test      r15d,r15d
       je        short M36_L00
       mov       rdi,[rbx]
       call      qword ptr [7BC876160600]
       mov       rdi,rax
       movsxd    rsi,r15d
       call      qword ptr [7BC87615D178]; CORINFO_HELP_NEWARR_1_DIRECT
       mov       r14,rax
       mov       rdi,[rbx+8]
       mov       edx,r15d
       mov       rsi,r14
       call      qword ptr [7BC87616BDD0]; Precode of System.Array.Copy(System.Array, System.Array, Int32)
       mov       rax,r14
       add       rsp,10
       pop       rbx
       pop       r14
       pop       r15
       ret
M36_L00:
       mov       rdi,[rbx]
       call      qword ptr [7BC87615FDB0]
       mov       rdi,rax
       call      qword ptr [7BC87615D190]; Precode of System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rax]
       add       rsp,10
       pop       rbx
       pop       r14
       pop       r15
       ret
; Total bytes of code 110
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath..ctor(System.Func`2<System.Object,System.Object>[], System.Type, System.Reflection.PropertyInfo[])
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-28],rax
       mov       [rbp-8],rdi
       mov       [rbp-10],rsi
       mov       [rbp-18],rdx
       mov       [rbp-20],rcx
       mov       rdi,offset MT_System.Collections.Generic.Dictionary<System.Type, System.Delegate>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-28],rax
       mov       rdi,[rbp-28]
       call      qword ptr [7BC876E9D7D0]; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-8]
       lea       rdi,[rax+20]
       mov       rsi,[rbp-28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-8]
       call      qword ptr [7BC87651C270]; System.Object..ctor()
       mov       rax,[rbp-8]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-8]
       lea       rdi,[rax+10]
       mov       rsi,[rbp-18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-8]
       lea       rdi,[rax+18]
       mov       rsi,[rbp-20]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 146
```
```assembly
; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|46_0(System.RuntimeType)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp-30],rdi
       lea       rdi,[rbp-30]
       mov       [rbp-98],rdi
       lea       rsi,[rbp-38]
       mov       [rbp-0A0],rsi
       lea       rdi,[rbp-90]
       call      qword ptr [7BC87615D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-98]
       mov       rsi,[rbp-0A0]
       call      qword ptr [rax]
       lea       rdi,[rbp-90]
       call      qword ptr [7BC87615D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-38]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 122
```
```assembly
; System.ModuleHandle.GetModuleType(System.Reflection.RuntimeModule)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,48
       vzeroupper
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp-30],rdi
       lea       rdi,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rbx,rax
       mov       rdi,rsp
       mov       [rbp-58],rdi
       mov       rdi,rbp
       mov       [rbp-48],rdi
       mov       rdi,[rbp-30]
       mov       rsi,[rdi+18]
       lea       rdi,[rbp-30]
       lea       rdx,[rbp-38]
       mov       rax,7BC876966D68
       mov       [rbp-60],rax
       lea       rax,[M39_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rbx+8],rax
       mov       byte ptr [rbx+4],0
       mov       rax,7BC8F4B17A60
       call      rax
M39_L00:
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M39_L01
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M39_L01:
       mov       rax,[rbp-68]
       mov       [rbx+8],rax
       mov       rax,[rbp-38]
       add       rsp,48
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 169
```
```assembly
; System.String.GetNonRandomizedHashCode()
       push      rbp
       sub       rsp,10
       lea       rbp,[rsp+10]
       xor       eax,eax
       mov       [rbp-8],rax
       cmp       [rdi],dil
       lea       rax,[rdi+0C]
       mov       [rbp-8],rax
       mov       eax,15051505
       mov       ecx,15051505
       mov       rdx,[rbp-8]
       mov       edi,[rdi+8]
       cmp       edi,2
       jle       short M40_L01
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M40_L00:
       add       edi,0FFFFFFFC
       mov       esi,eax
       rol       esi,5
       add       eax,esi
       xor       eax,[rdx]
       mov       esi,ecx
       rol       esi,5
       add       ecx,esi
       xor       ecx,[rdx+4]
       add       rdx,8
       cmp       edi,2
       jg        short M40_L00
M40_L01:
       test      edi,edi
       jle       short M40_L02
       mov       edi,ecx
       rol       edi,5
       add       edi,ecx
       mov       ecx,edi
       xor       ecx,[rdx]
M40_L02:
       imul      ecx,5D588B65
       add       eax,ecx
       add       rsp,10
       pop       rbp
       ret
; Total bytes of code 124
```
```assembly
; System.HashCode.Combine[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](Int32, Int32)
       push      rbp
       mov       rbp,rsp
       imul      eax,edi,0C2B2AE3D
       add       eax,0AACC7C3C
       rol       eax,11
       imul      eax,27D4EB2F
       imul      ecx,esi,0C2B2AE3D
       add       eax,ecx
       rol       eax,11
       imul      eax,27D4EB2F
       mov       ecx,eax
       shr       ecx,0F
       xor       ecx,eax
       imul      eax,ecx,85EBCA77
       mov       ecx,eax
       shr       ecx,0D
       xor       ecx,eax
       imul      eax,ecx,0C2B2AE3D
       mov       ecx,eax
       shr       ecx,10
       xor       eax,ecx
       pop       rbp
       ret
; Total bytes of code 76
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
       push      rbp
       push      rbx
       push      rax
       lea       rbp,[rsp+10]
       mov       rax,7BA915000038
       mov       rax,[rax]
       mov       rcx,[rdx]
       add       rax,10
       rorx      r8,rcx,20
       xor       r8,rsi
       mov       r9,9E3779B97F4A7C15
       imul      r8,r9
       mov       r9d,[rax]
       shrx      r8,r8,r9
       xor       r9d,r9d
       xchg      ax,ax
M42_L00:
       lea       r10d,[r8+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r11d,[r10]
       and       r11d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M42_L01
       mov       rbx,rsi
       xor       rbx,[r10+10]
       cmp       rbx,1
       jbe       short M42_L04
M42_L01:
       test      r11d,r11d
       je        short M42_L02
       inc       r9d
       add       r8d,r9d
       and       r8d,[rax+4]
       cmp       r9d,8
       jl        short M42_L00
M42_L02:
       call      qword ptr [7BC8775BD0B0]
M42_L03:
       nop
       add       rsp,8
       pop       rbx
       pop       rbp
       ret
M42_L04:
       cmp       r11d,[r10]
       jne       short M42_L02
       cmp       ebx,1
       jne       short M42_L02
       mov       rsi,rdx
       call      00007BC8F4C16340
       jmp       short M42_L03
; Total bytes of code 160
```
```assembly
; System.RuntimeType.SanityCheckGenericArguments(System.RuntimeType[], System.RuntimeType[])
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       vzeroupper
       lea       rbp,[rsp+40]
       mov       [rbp-30],rsi
       test      rdi,rdi
       je        near ptr M43_L05
       mov       r15d,[rdi+8]
       test      r15d,r15d
       jle       near ptr M43_L04
       lea       r14,[rdi+10]
       mov       r13d,r15d
M43_L00:
       mov       [rbp-40],r14
       mov       r12,[r14]
       test      r12,r12
       je        near ptr M43_L09
       mov       [rbp-38],r12
       mov       rdi,[r12+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-38]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       near ptr M43_L06
M43_L01:
       cmp       ebx,0F
       je        near ptr M43_L10
       mov       rdi,[r12+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-38]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       near ptr M43_L07
M43_L02:
       cmp       ebx,1B
       je        near ptr M43_L10
       mov       rdi,[r12+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-38]
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       short M43_L08
M43_L03:
       cmp       ebx,10
       je        near ptr M43_L10
       mov       rdi,7BC8F0801B30
       cmp       r12,rdi
       je        short M43_L10
       mov       r14,[rbp-40]
       add       r14,8
       dec       r13d
       jne       near ptr M43_L00
M43_L04:
       mov       rbx,[rbp-30]
       cmp       [rbx+8],r15d
       jne       near ptr M43_L11
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M43_L05:
       mov       edi,0CCF
       mov       rsi,7BC875644000
       call      qword ptr [7BC87651EF40]
       mov       rdi,rax
       call      qword ptr [7BC8775B7FC0]
       int       3
M43_L06:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M43_L01
M43_L07:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M43_L02
M43_L08:
       call      CORINFO_HELP_POLL_GC
       jmp       short M43_L03
M43_L09:
       xor       edi,edi
       call      qword ptr [7BC8775B7FC0]
       int       3
M43_L10:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [7BC8775BCC60]
       mov       rdi,rax
       mov       rsi,r12
       call      qword ptr [7BC8775BCBB8]
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7BC8768FF768]
       mov       rdi,r15
       call      CORINFO_HELP_THROW
       int       3
M43_L11:
       mov       rdi,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7BC8775BCC48]
       mov       r13,rax
       mov       [r14+8],r15d
       mov       rdi,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       edi,[rbx+8]
       mov       [r15+8],edi
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,r15
       mov       rsi,r14
       mov       rdi,r13
       call      qword ptr [7BC8768FF750]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7BC8768FF768]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 504
```
```assembly
; System.RuntimeMethodHandle.<GetStubIfNeeded>g__GetStubIfNeededWorker|47_0(System.RuntimeMethodHandleInternal, System.RuntimeType, System.RuntimeType[])
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+80]
       mov       [rbp-30],rsi
       mov       [rbp-38],rdx
       mov       rbx,rdi
       lea       rdi,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r15,rax
       mov       rsi,rsp
       mov       [rbp-68],rsi
       mov       rsi,rbp
       mov       [rbp-58],rsi
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       lea       rsi,[rbp-30]
       mov       [rbp-48],rsi
       mov       rsi,[rbp-30]
       test      rsi,rsi
       jne       short M44_L03
       xor       edx,edx
M44_L00:
       mov       [rbp-40],rdx
       mov       rsi,[rbp-48]
       mov       rdx,[rbp-40]
       mov       rdi,rbx
       lea       rcx,[rbp-38]
       mov       rax,7BC876968BE8
       mov       [rbp-70],rax
       lea       rax,[M44_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       mov       rax,7BC8F4B16570
       call      rax
M44_L01:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7BC8F4CEBEE0],0
       je        short M44_L02
       call      qword ptr [7BC8F4CD83C8]; CORINFO_HELP_STOP_FOR_GC
M44_L02:
       mov       rcx,[rbp-78]
       mov       [r15+8],rcx
       add       rsp,58
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M44_L03:
       mov       rdx,[rsi+18]
       jmp       short M44_L00
; Total bytes of code 208
```
```assembly
; System.RuntimeType.GetMethodBase(System.RuntimeType, System.RuntimeMethodHandleInternal)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,28
       lea       rbp,[rsp+50]
       mov       rbx,rdi
       mov       r15,rsi
       mov       rdi,r15
       call      00007BC8F4B15BA0
       test      eax,eax
       jne       near ptr M45_L09
       mov       rdi,r15
       call      00007BC8F4B141E0
       mov       rdi,[rax+20]
       add       rdi,10
       mov       r14,[rdi]
       test      r14,r14
       jne       short M45_L00
       mov       rdi,rax
       call      qword ptr [7BC876515C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       mov       r14,rax
M45_L00:
       mov       r13,r14
       xor       r12d,r12d
       test      rbx,rbx
       cmove     rbx,r13
       cmp       rbx,r13
       jne       near ptr M45_L11
M45_L01:
       test      r12,r12
       jne       short M45_L02
       mov       rdi,r15
       mov       rsi,r13
       call      00007BC8F4B164C0
       mov       r14,rax
       test      r14,r14
       je        short M45_L02
       jmp       short M45_L03
M45_L02:
       mov       rdi,r15
       mov       rsi,r13
       mov       rdx,r12
       call      qword ptr [7BC876E9FAB0]; System.RuntimeMethodHandle.<GetStubIfNeeded>g__GetStubIfNeededWorker|47_0(System.RuntimeMethodHandleInternal, System.RuntimeType, System.RuntimeType[])
       mov       r14,rax
M45_L03:
       mov       rdi,r14
       call      00007BC8F4B17380
       test      eax,eax
       jne       short M45_L07
       mov       rdi,r14
       call      00007BC8F4B15B20
       test      eax,eax
       je        near ptr M45_L24
       mov       rdi,r14
       call      00007BC8F4B15B60
       test      eax,eax
       jne       near ptr M45_L24
       mov       rdi,[rbx+10]
       test      rdi,rdi
       je        short M45_L04
       mov       rdi,[rdi]
       test      rdi,rdi
       je        short M45_L04
       jmp       short M45_L05
M45_L04:
       mov       rdi,rbx
       call      qword ptr [7BC8768FCA08]; System.RuntimeType.InitializeCache()
       mov       rdi,rax
M45_L05:
       mov       rsi,r14
       cmp       [rdi],edi
       call      qword ptr [7BC877525B00]; System.RuntimeType+RuntimeTypeCache.GetGenericMethodInfo(System.RuntimeMethodHandleInternal)
M45_L06:
       nop
       add       rsp,28
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M45_L07:
       mov       rdi,[rbx+10]
       test      rdi,rdi
       je        near ptr M45_L23
       jmp       near ptr M45_L22
M45_L08:
       cmp       [r15],r15b
       lea       rdx,[r15+48]
       mov       rdi,r15
       mov       rsi,7BC876FC5728
       call      qword ptr [7BC8768FC9C0]; System.RuntimeType+RuntimeTypeCache.GetMemberCache[[System.__Canon, System.Private.CoreLib]](MemberInfoCache`1<System.__Canon> ByRef)
       mov       rdi,[r15+48]
       mov       rsi,r13
       mov       rdx,r14
       mov       ecx,1
       cmp       [rdi],edi
       call      qword ptr [7BC876E97510]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].AddMethod(System.RuntimeType, System.RuntimeMethodHandleInternal, CacheType)
       jmp       short M45_L06
M45_L09:
       mov       rdi,r15
       call      00007BC8F4B15BC0
       test      rax,rax
       je        short M45_L10
       mov       rdi,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       add       rsp,28
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax+20]
M45_L10:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M45_L11:
       mov       rdi,rbx
       mov       rsi,r13
       cmp       [rdi],edi
       call      qword ptr [7BC87564A510]; Precode of System.RuntimeType.IsSubclassOf(System.Type)
       test      eax,eax
       jne       near ptr M45_L01
       mov       rdi,rbx
       call      qword ptr [7BC8775BD368]
       test      eax,eax
       je        near ptr M45_L15
       mov       rdi,r15
       call      qword ptr [7BC8775BD380]
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,9
       mov       ecx,34
       call      qword ptr [7BC87564A3C8]
       mov       rsi,rax
       mov       rdi,offset MT_System.Reflection.MethodBase[]
       call      qword ptr [7BC8765158D8]
       mov       r14,rax
       xor       eax,eax
       mov       [rbp-2C],eax
       xor       ecx,ecx
       jmp       short M45_L14
M45_L12:
       mov       [rbp-38],rcx
       mov       rsi,[r14+rcx*8+10]
       mov       rdi,offset MT_System.IRuntimeMethodInfo
       call      qword ptr [7BC876E96538]; System.Runtime.CompilerServices.CastHelpers.ChkCastInterface(Void*, System.Object)
       mov       rdi,rax
       mov       r11,7BC875650740
       call      qword ptr [r11]
       cmp       rax,r15
       jne       short M45_L13
       mov       edi,1
       mov       [rbp-2C],edi
M45_L13:
       mov       rcx,[rbp-38]
       inc       ecx
M45_L14:
       cmp       [r14+8],ecx
       jg        short M45_L12
       cmp       dword ptr [rbp-2C],0
       jne       near ptr M45_L01
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [7BC8775BCCD8]
       mov       rdi,rax
       mov       rsi,rbx
       mov       rdx,r13
       call      qword ptr [7BC8768FF750]
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7BC8768FF768]
       mov       rdi,r15
       call      CORINFO_HELP_THROW
       int       3
M45_L15:
       mov       rdi,r13
       cmp       [rdi],edi
       call      qword ptr [7BC87564A280]; System.RuntimeType.get_IsGenericType()
       test      eax,eax
       je        near ptr M45_L21
       mov       rdi,r13
       call      qword ptr [7BC87564A2D0]; Precode of System.RuntimeType.GetGenericTypeDefinition()
       mov       rsi,rax
       mov       rdi,offset MT_System.RuntimeType
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       r14,rax
       mov       rax,rbx
       test      rax,rax
       je        short M45_L18
M45_L16:
       mov       [rbp-40],rax
       mov       rcx,rax
       mov       [rbp-48],rcx
       mov       rdi,rcx
       call      qword ptr [7BC87564A280]; System.RuntimeType.get_IsGenericType()
       test      eax,eax
       je        short M45_L17
       mov       rdi,[rbp-48]
       call      qword ptr [7BC87564A288]; Precode of System.RuntimeType.get_IsGenericTypeDefinition()
       test      eax,eax
       jne       short M45_L17
       mov       rdi,[rbp-40]
       call      qword ptr [7BC87564A2D0]; Precode of System.RuntimeType.GetGenericTypeDefinition()
       mov       rsi,rax
       mov       rdi,offset MT_System.RuntimeType
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rdi,rax
       mov       [rbp-48],rdi
M45_L17:
       mov       rdi,[rbp-48]
       cmp       rdi,r14
       je        short M45_L19
       mov       rdi,[rbp-40]
       call      qword ptr [7BC876E9C750]; System.RuntimeType.GetBaseType()
       mov       rdi,rax
       test      rdi,rdi
       mov       rax,rdi
       jne       short M45_L16
M45_L18:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7BC8775BCCD8]
       mov       rdi,rax
       mov       rsi,rbx
       mov       rdx,r13
       call      qword ptr [7BC8768FF750]
       mov       rsi,rax
       mov       rdi,r12
       call      qword ptr [7BC8768FF768]
       mov       rdi,r12
       call      CORINFO_HELP_THROW
       int       3
M45_L19:
       mov       rdi,[rbp-40]
       mov       r13,rdi
       mov       rdi,r15
       call      00007BC8F4B15B60
       test      eax,eax
       jne       short M45_L20
       mov       rdi,r15
       call      qword ptr [7BC8775BD398]
       mov       r12,rax
M45_L20:
       mov       rdi,r15
       mov       rsi,r13
       call      00007BC8F4B16920
       mov       r15,rax
       jmp       near ptr M45_L01
M45_L21:
       mov       rdi,r13
       mov       rsi,rbx
       call      qword ptr [7BC87564A568]; Precode of System.RuntimeType.IsAssignableFrom(System.Reflection.TypeInfo)
       test      eax,eax
       jne       near ptr M45_L01
       call      qword ptr [7BC8775BCCD8]
       mov       r12,rax
       mov       rdi,rbx
       call      qword ptr [7BC87564A180]
       mov       r15,rax
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,r14
       call      qword ptr [7BC87564A180]
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,r12
       call      qword ptr [7BC8768FF750]
       mov       rsi,rax
       mov       rdi,r13
       call      qword ptr [7BC8768FF768]
       mov       rdi,r13
       call      CORINFO_HELP_THROW
       int       3
M45_L22:
       mov       r15,[rdi]
       test      r15,r15
       je        short M45_L23
       jmp       near ptr M45_L08
M45_L23:
       mov       rdi,rbx
       call      qword ptr [7BC8768FCA08]; System.RuntimeType.InitializeCache()
       mov       r15,rax
       jmp       near ptr M45_L08
M45_L24:
       cmp       qword ptr [rbx+10],0
       je        short M45_L25
       mov       rdi,[rbx+10]
       mov       rdi,[rdi]
       test      rdi,rdi
       je        short M45_L25
       jmp       short M45_L26
M45_L25:
       mov       rdi,rbx
       call      qword ptr [7BC8768FCA08]; System.RuntimeType.InitializeCache()
       mov       rdi,rax
M45_L26:
       mov       rsi,r13
       mov       rdx,r14
       cmp       [rdi],edi
       call      qword ptr [7BC8775BD3B0]; System.RuntimeType+RuntimeTypeCache.GetMethod(System.RuntimeType, System.RuntimeMethodHandleInternal)
       jmp       near ptr M45_L06
; Total bytes of code 1065
```
```assembly
; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       push      r15
       push      rbx
       push      rax
       mov       rbx,rdi
       call      qword ptr [7BC876165A48]
       mov       r15,rax
       mov       rdx,[rbx+38]
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [7BC87616CF00]; Precode of System.Signature..ctor(System.IRuntimeMethodInfo, System.RuntimeType)
       lea       rdi,[rbx+30]
       mov       rsi,r15
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       rax,r15
       add       rsp,8
       pop       rbx
       pop       r15
       ret
; Total bytes of code 56
```
```assembly
; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       mov       r15,rdi
       mov       r13,rsi
       mov       rbx,rdx
       mov       r14,rcx
       call      qword ptr [7BC87615D4E0]
       mov       r12,rax
       lea       rax,[r12+18]
       mov       rsi,rax
       mov       [rbp-40],rsi
       mov       rax,rsi
       cmp       dword ptr [rax],0
       jl        short M47_L01
       cmp       dword ptr [rax],0
       jg        short M47_L00
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,rax
       call      qword ptr [7BC87616E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M47_L01
M47_L00:
       lea       rax,[r12+14]
       cmp       dword ptr [rax],0
       jl        short M47_L05
       cmp       dword ptr [rax],0
       jg        short M47_L01
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,rax
       call      qword ptr [7BC87616E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M47_L05
M47_L01:
       add       r12,14
       cmp       dword ptr [r12],0
       jl        short M47_L03
       cmp       dword ptr [r12],0
       jg        short M47_L02
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,r12
       call      qword ptr [7BC87616E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M47_L03
M47_L02:
       mov       rsi,[rbp-40]
       cmp       dword ptr [rsi],0
       jl        short M47_L04
       cmp       dword ptr [rsi],0
       jg        short M47_L03
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       call      qword ptr [7BC87616E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M47_L04
M47_L03:
       xor       edi,edi
       mov       [r13],edi
       jmp       short M47_L06
M47_L04:
       mov       dword ptr [r13],15
       jmp       short M47_L06
M47_L05:
       mov       dword ptr [r13],2A
M47_L06:
       mov       r13d,[r15+8]
       mov       edi,r13d
       call      qword ptr [7BC876168E70]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7BC87615D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       byte ptr [r14],0
       xor       r12d,r12d
       cmp       r12d,r13d
       jge       near ptr M47_L14
M47_L07:
       mov       eax,r12d
       mov       [rbp-30],rax
       mov       rcx,[r15+rax*8+10]
       mov       [rbp-38],rcx
       mov       rdi,rcx
       cmp       [rdi],edi
       call      qword ptr [7BC87616D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,10
       jne       short M47_L10
       mov       rax,[rbp-38]
       mov       rdi,[rax+18]
       call      qword ptr [7BC87616CBA8]
       test      rax,rax
       je        short M47_L08
       mov       rdi,rax
       call      qword ptr [7BC87616CB40]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdi,rax
       jmp       short M47_L09
M47_L08:
       xor       edi,edi
M47_L09:
       call      qword ptr [7BC87616A1E0]
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       near ptr M47_L15
       mov       rcx,[rbp-30]
       lea       rdi,[rdi+rcx*4+10]
       or        dword ptr [rdi],2
       mov       byte ptr [r14],1
       mov       [rbp-38],rax
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7BC87616D170]; Precode of System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        short M47_L10
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       near ptr M47_L15
       mov       rax,[rbp-30]
       lea       rdi,[rdi+rax*4+10]
       or        dword ptr [rdi],4
M47_L10:
       mov       rdi,[rbp-38]
       call      qword ptr [7BC87616D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,0F
       je        short M47_L12
       mov       rdi,[rbp-38]
       call      qword ptr [7BC87616D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,1B
       je        short M47_L11
       mov       rdi,[rbp-38]
       call      qword ptr [7BC87616D0E8]; Precode of System.RuntimeType.get_IsActualValueType()
       test      eax,eax
       je        short M47_L13
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       short M47_L15
       mov       rax,[rbp-30]
       lea       rdi,[rdi+rax*4+10]
       or        dword ptr [rdi],3
       mov       rdi,[rbp-38]
       call      qword ptr [7BC87616D170]; Precode of System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        short M47_L13
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M47_L15
       mov       rcx,[rbp-30]
       lea       rcx,[rax+rcx*4+10]
       or        dword ptr [rcx],4
       jmp       short M47_L13
M47_L11:
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M47_L15
       mov       rcx,[rbp-30]
       lea       rcx,[rax+rcx*4+10]
       or        dword ptr [rcx],1
       jmp       short M47_L13
M47_L12:
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M47_L15
       mov       rcx,[rbp-30]
       lea       rax,[rax+rcx*4+10]
       or        dword ptr [rax],3
M47_L13:
       inc       r12d
       cmp       r12d,r13d
       jl        near ptr M47_L07
M47_L14:
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M47_L15:
       call      qword ptr [7BC87615D0C8]
       int       3
; Total bytes of code 594
```
```assembly
; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       xor       r15d,r15d
       mov       rdi,rbx
       cmp       [rdi],edi
       call      qword ptr [7BC876176648]; Precode of System.Reflection.RuntimeMethodInfo.get_DeclaringType()
       mov       r14,rax
       mov       rdi,rbx
       call      qword ptr [7BC876176670]; Precode of System.Reflection.RuntimeMethodInfo.get_ContainsGenericParameters()
       test      eax,eax
       jne       near ptr M48_L05
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M48_L00
       mov       rdi,rbx
       call      qword ptr [7BC876176690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M48_L00:
       mov       rdi,[rax+18]
       call      qword ptr [7BC876176698]; Precode of System.Reflection.RuntimeMethodInfo.<ComputeAndUpdateInvocationFlags>g__IsDisallowedByRefType|96_0(System.Type)
       test      eax,eax
       jne       near ptr M48_L05
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M48_L01
       mov       rdi,rbx
       call      qword ptr [7BC876176690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M48_L01:
       test      byte ptr [rax+34],2
       jne       short M48_L05
       test      r14,r14
       je        short M48_L03
       mov       rdi,r14
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       test      eax,eax
       jne       short M48_L02
       mov       rdi,r14
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       mov       edi,100
       test      eax,eax
       cmovne    r15d,edi
       jmp       short M48_L03
M48_L02:
       mov       r15d,2
M48_L03:
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M48_L04
       mov       rdi,rbx
       call      qword ptr [7BC876176690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M48_L04:
       mov       rdi,[rax+18]
       cmp       [rdi],edi
       call      qword ptr [7BC87616D110]; Precode of System.RuntimeType.get_IsByRefLike()
       mov       ecx,r15d
       or        ecx,100
       test      eax,eax
       cmovne    r15d,ecx
       jmp       short M48_L06
M48_L05:
       mov       r15d,2
M48_L06:
       mov       eax,r15d
       or        eax,1
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 233
```
```assembly
; System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,98
       lea       rbp,[rsp+0C0]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rsi
       mov       rdi,[rdi+8]
       mov       [rbp-40],rdi
       lea       rdi,[rbp-38]
       mov       [rbp-0A4],rdi
       mov       rsi,rdx
       mov       [rbp-0AC],rsi
       lea       rdx,[rbp-40]
       mov       [rbp-0B4],rdx
       lea       r8,[rbp-30]
       mov       [rbp-0BC],r8
       xor       ecx,ecx
       mov       [rbp-9C],ecx
       lea       rdi,[rbp-98]
       call      qword ptr [7BC87615D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-0A4]
       mov       rsi,[rbp-0AC]
       mov       rdx,[rbp-0B4]
       mov       r8,[rbp-0BC]
       mov       ecx,[rbp-9C]
       call      qword ptr [rax]
       lea       rdi,[rbp-98]
       call      qword ptr [7BC87615D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-30]
       add       rsp,98
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 185
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.Box(System.Runtime.CompilerServices.MethodTable*, Byte ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       cmp       [r15],r15b
       mov       rdi,rbx
       call      qword ptr [7BC87616CB80]
       mov       r14,rax
       test      r14,r14
       jne       short M50_L00
       mov       rdi,rbx
       call      qword ptr [7BC87616CCC8]
       mov       r14,rax
M50_L00:
       test      dword ptr [rbx],1000000
       jne       short M50_L01
       cmp       [r14],r14b
       lea       r13,[r14+8]
       mov       rdi,rbx
       call      qword ptr [7BC876175CC0]
       mov       edx,eax
       mov       rdi,r13
       mov       rsi,r15
       call      qword ptr [7BC87616F090]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M50_L03
M50_L01:
       cmp       [r14],r14b
       lea       rdi,[r14+8]
       mov       esi,[rbx+4]
       add       esi,0FFFFFFF0
       mov       edx,esi
       cmp       rdx,4000
       jbe       short M50_L02
       mov       rsi,r15
       call      qword ptr [7BC87616C120]
       jmp       short M50_L03
M50_L02:
       mov       rsi,r15
       call      qword ptr [7BC87616C0F8]
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       je        short M50_L03
       call      qword ptr [7BC87615D130]; CORINFO_HELP_POLL_GC
M50_L03:
       mov       rax,r14
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 165
```
```assembly
; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       push      rbp
       mov       rbp,rsp
       cmp       rsi,8
       jb        short M51_L01
M51_L00:
       xor       eax,eax
       mov       [rdi+rsi*8-8],rax
       mov       [rdi+rsi*8-10],rax
       mov       [rdi+rsi*8-18],rax
       mov       [rdi+rsi*8-20],rax
       mov       [rdi+rsi*8-28],rax
       mov       [rdi+rsi*8-30],rax
       mov       [rdi+rsi*8-38],rax
       mov       [rdi+rsi*8-40],rax
       add       rsi,0FFFFFFFFFFFFFFF8
       cmp       rsi,8
       jae       short M51_L00
M51_L01:
       cmp       rsi,4
       jb        short M51_L05
       xor       eax,eax
       mov       [rdi+10],rax
       mov       [rdi+18],rax
       mov       [rdi+rsi*8-18],rax
       mov       [rdi+rsi*8-10],rax
M51_L02:
       xor       eax,eax
       mov       [rdi+8],rax
       mov       [rdi+rsi*8-8],rax
M51_L03:
       xor       eax,eax
       mov       [rdi],rax
M51_L04:
       pop       rbp
       ret
M51_L05:
       cmp       rsi,2
       jae       short M51_L02
       test      rsi,rsi
       jne       short M51_L03
       jmp       short M51_L04
; Total bytes of code 119
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       mov       rbp,rsp
       mov       rax,rdi
       sub       rax,rsi
       cmp       rax,rdx
       jb        near ptr M52_L11
       mov       rax,rsi
       sub       rax,rdi
       cmp       rax,rdx
       jb        near ptr M52_L11
       lea       rax,[rsi+rdx]
       lea       rcx,[rdi+rdx]
       cmp       rdx,10
       ja        short M52_L02
       test      dl,18
       je        short M52_L00
       mov       rdx,[rsi]
       mov       [rdi],rdx
       mov       rsi,[rax-8]
       mov       [rcx-8],rsi
       jmp       short M52_L05
M52_L00:
       test      dl,4
       je        short M52_L01
       mov       edx,[rsi]
       mov       [rdi],edx
       mov       esi,[rax-4]
       mov       [rcx-4],esi
       jmp       short M52_L05
M52_L01:
       test      rdx,rdx
       je        short M52_L05
       movzx     esi,byte ptr [rsi]
       mov       [rdi],sil
       test      dl,2
       je        short M52_L05
       movsx     rdx,word ptr [rax-2]
       mov       [rcx-2],dx
       jmp       short M52_L05
M52_L02:
       cmp       rdx,40
       ja        short M52_L06
M52_L03:
       vmovups   xmm0,[rsi]
       vmovups   [rdi],xmm0
       cmp       rdx,20
       ja        short M52_L09
M52_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [rcx-10],xmm0
M52_L05:
       vzeroupper
       pop       rbp
       ret
M52_L06:
       cmp       rdx,800
       ja        near ptr M52_L12
       cmp       rdx,100
       jae       short M52_L10
M52_L07:
       mov       r8,rdx
       shr       r8,6
M52_L08:
       vmovdqu   ymm0,ymmword ptr [rsi]
       vmovdqu   ymmword ptr [rdi],ymm0
       vmovdqu   ymm0,ymmword ptr [rsi+20]
       vmovdqu   ymmword ptr [rdi+20],ymm0
       add       rdi,40
       add       rsi,40
       dec       r8
       jne       short M52_L08
       and       rdx,3F
       cmp       rdx,10
       ja        short M52_L03
       jmp       short M52_L04
M52_L09:
       vmovups   xmm0,[rsi+10]
       vmovups   [rdi+10],xmm0
       cmp       rdx,30
       jbe       short M52_L04
       vmovups   xmm0,[rsi+20]
       vmovups   [rdi+20],xmm0
       jmp       short M52_L04
M52_L10:
       mov       r8,rdi
       and       r8,3F
       neg       r8
       add       r8,40
       vmovdqu   ymm0,ymmword ptr [rsi]
       vmovdqu   ymmword ptr [rdi],ymm0
       vmovdqu   ymm0,ymmword ptr [rsi+20]
       vmovdqu   ymmword ptr [rdi+20],ymm0
       add       rsi,r8
       add       rdi,r8
       sub       rdx,r8
       jmp       short M52_L07
M52_L11:
       cmp       rdi,rsi
       jne       short M52_L12
       cmp       [rsi],sil
       jmp       near ptr M52_L05
M52_L12:
       cmp       [rdi],dil
       cmp       [rsi],sil
       vzeroupper
       pop       rbp
       jmp       qword ptr [7BC8765166D0]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 321
```
```assembly
; System.RuntimeType.get_IsActualValueType()
       push      rbp
       mov       rbp,rsp
       mov       rax,[rdi+18]
       test      al,2
       je        short M53_L00
       xor       eax,eax
       jmp       short M53_L01
M53_L00:
       mov       eax,[rax]
       and       eax,0C0000
       cmp       eax,40000
       sete      al
       movzx     eax,al
M53_L01:
       pop       rbp
       ret
; Total bytes of code 36
```
```assembly
; System.RuntimeType.GetCorElementType()
       push      rbx
       sub       rsp,10
       vzeroupper
       mov       rbx,rdi
       mov       [rsp+8],rbx
       mov       rdi,[rbx+18]
       mov       rax,7BC8F4A853B0
       call      rax
       movzx     ebx,al
       cmp       dword ptr [7BC8F4CEBEE0],0
       jne       short M54_L01
M54_L00:
       mov       eax,ebx
       add       rsp,10
       pop       rbx
       ret
M54_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M54_L00
; Total bytes of code 59
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbp
       push      rbx
       lea       rbp,[rsp+8]
       test      rsi,rsi
       je        near ptr M55_L08
       lea       rbx,[rdi+rsi]
       cmp       rsi,10
       ja        short M55_L02
       test      sil,18
       jne       short M55_L01
       test      sil,4
       jne       short M55_L00
       mov       byte ptr [rdi],0
       test      sil,2
       je        near ptr M55_L08
       mov       word ptr [rbx-2],0
       jmp       near ptr M55_L08
M55_L00:
       xor       esi,esi
       mov       [rdi],esi
       mov       [rbx-4],esi
       jmp       near ptr M55_L08
M55_L01:
       xor       esi,esi
       mov       [rdi],rsi
       mov       [rbx-8],rsi
       jmp       near ptr M55_L08
M55_L02:
       cmp       rsi,40
       jbe       short M55_L06
       cmp       rsi,400
       jbe       short M55_L03
       cmp       [rdi],dil
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       pop       rbx
       pop       rbp
       jmp       qword ptr [rax]
M55_L03:
       cmp       rsi,100
       jb        short M55_L04
       mov       rax,rdi
       and       rax,3F
       neg       rax
       add       rax,40
       xorps     xmm0,xmm0
       movups    [rdi],xmm0
       movups    [rdi+10],xmm0
       movups    [rdi+20],xmm0
       movups    [rdi+30],xmm0
       add       rdi,rax
       sub       rsi,rax
M55_L04:
       mov       rax,rsi
       shr       rax,6
M55_L05:
       xorps     xmm0,xmm0
       movups    [rdi],xmm0
       movups    [rdi+10],xmm0
       movups    [rdi+20],xmm0
       movups    [rdi+30],xmm0
       add       rdi,40
       dec       rax
       jne       short M55_L05
       and       rsi,3F
       cmp       rsi,10
       jbe       short M55_L07
M55_L06:
       xorps     xmm0,xmm0
       movups    [rdi],xmm0
       cmp       rsi,20
       jbe       short M55_L07
       xorps     xmm0,xmm0
       movups    [rdi+10],xmm0
       cmp       rsi,30
       jbe       short M55_L07
       xorps     xmm0,xmm0
       movups    [rdi+20],xmm0
M55_L07:
       xorps     xmm0,xmm0
       movups    [rbx-10],xmm0
M55_L08:
       pop       rbx
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; System.RuntimeType.get_IsNullableOfT()
       push      rbp
       mov       rbp,rsp
       mov       rax,[rdi+18]
       test      al,2
       je        short M56_L00
       xor       eax,eax
       jmp       short M56_L01
M56_L00:
       mov       eax,[rax]
       and       eax,0F0000
       cmp       eax,50000
       sete      al
       movzx     eax,al
M56_L01:
       pop       rbp
       ret
; Total bytes of code 36
```
```assembly
; System.Type.get_DefaultBinder()
       push      rbp
       push      rbx
       push      rax
       lea       rbp,[rsp+10]
       call      qword ptr [7BC87615D6E0]
       mov       rbx,rax
       mov       rax,[rbx]
       test      rax,rax
       jne       short M57_L00
       call      qword ptr [7BC876165B38]
       mov       rsi,rax
       mov       rdi,rbx
       test      rdi,rdi
       je        short M57_L01
       xor       edx,edx
       call      qword ptr [7BC876173038]
       test      rax,rax
       cmove     rax,[rbx]
M57_L00:
       add       rsp,8
       pop       rbx
       pop       rbp
       ret
M57_L01:
       call      qword ptr [7BC876170A88]
       int       3
; Total bytes of code 71
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       mov       [rbp-30],rsi
       mov       [rbp-94],rdi
       lea       rdx,[rbp-30]
       mov       [rbp-9C],rdx
       xor       esi,esi
       mov       [rbp-8C],esi
       lea       rdi,[rbp-88]
       call      qword ptr [7BC87615D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-94]
       mov       rdx,[rbp-9C]
       mov       esi,[rbp-8C]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rdi,[rbp-88]
       call      qword ptr [7BC87615D128]; CORINFO_HELP_JIT_PINVOKE_END
       xor       eax,eax
       test      ebx,ebx
       cmovne    rax,[rbp-30]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 133
```
```assembly
; System.Object.GetType()
       push      rbx
       mov       rbx,rdi
       mov       rdi,[rbx]
       mov       rax,[rdi+20]
       add       rax,10
       mov       rax,[rax]
       test      rax,rax
       jne       short M59_L00
       call      qword ptr [7BC876515C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
M59_L00:
       nop
       pop       rbx
       ret
; Total bytes of code 32
```
```assembly
; System.RuntimeType.GetBaseType()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       push      rax
       lea       rbp,[rsp+30]
       mov       rbx,rdi
       mov       rdi,rbx
       call      qword ptr [7BC87616D100]; Precode of System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       near ptr M60_L06
       mov       rdi,rbx
       call      qword ptr [7BC87616CC88]
       test      eax,eax
       jne       short M60_L00
       mov       rdi,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M60_L00:
       mov       rdi,rbx
       cmp       [rdi],edi
       call      qword ptr [7BC87616D168]
       mov       r15,rax
       call      qword ptr [7BC87615D6C8]
       mov       r14,rax
       mov       r13,[r14+8]
       mov       r12d,[r15+8]
       test      r12d,r12d
       jle       short M60_L04
       add       r15,10
M60_L01:
       mov       rdi,[r15]
       call      qword ptr [7BC87616A1E0]
       mov       [rbp-30],rax
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7BC87616D100]; Precode of System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       short M60_L03
       mov       rdi,[rbp-30]
       call      qword ptr [7BC87616CC88]
       test      eax,eax
       je        short M60_L02
       mov       rdi,[rbp-30]
       call      qword ptr [7BC87616D140]
       mov       edi,eax
       and       edi,4
       and       eax,8
       or        edi,eax
       je        short M60_L03
M60_L02:
       mov       r13,[rbp-30]
M60_L03:
       add       r15,8
       dec       r12d
       jne       short M60_L01
M60_L04:
       cmp       [r14+8],r13
       jne       short M60_L05
       mov       rdi,rbx
       call      qword ptr [7BC87616D140]
       test      al,8
       cmovne    r13,[r14]
M60_L05:
       mov       rax,r13
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M60_L06:
       xor       eax,eax
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 249
```
```assembly
; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
       push      rbp
       sub       rsp,110
       lea       rbp,[rsp+110]
       vxorps    xmm8,xmm8,xmm8
       vmovdqu   ymmword ptr [rbp-0F0],ymm8
       vmovdqu   ymmword ptr [rbp-0D0],ymm8
       vmovdqu   ymmword ptr [rbp-0B0],ymm8
       vmovdqu   ymmword ptr [rbp-90],ymm8
       vmovdqu   ymmword ptr [rbp-70],ymm8
       vmovdqa   xmmword ptr [rbp-50],xmm8
       mov       [rbp-30],rdi
       mov       [rbp-38],rdi
       mov       [rbp-40],rsi
       mov       dword ptr [rbp-0E0],3E8
M61_L00:
       mov       eax,[rbp-0E0]
       dec       eax
       mov       [rbp-0E0],eax
       cmp       dword ptr [rbp-0E0],0
       jg        short M61_L01
       lea       rdi,[rbp-0E0]
       xor       esi,esi
       call      CORINFO_HELP_PATCHPOINT
M61_L01:
       mov       rdi,[rbp-40]
       cmp       [rdi],edi
       call      qword ptr [7BC8768FE388]; System.RuntimeType.get_Cache()
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7BC8768FE3A0]; System.RuntimeType+RuntimeTypeCache.get_GenericCache()
       mov       [rbp-48],rax
       mov       rax,[rbp-48]
       mov       rax,[rax]
       mov       [rbp-50],rax
       cmp       qword ptr [rbp-50],0
       jne       near ptr M61_L05
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+20]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M61_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-0C8],rax
       jmp       short M61_L03
M61_L02:
       mov       rdi,[rbp-38]
       mov       rsi,7BC876D00DF0
       call      qword ptr [7BC87651F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0C8],rax
M61_L03:
       mov       rax,[rbp-0C8]
       mov       [rbp-0D0],rax
       mov       rdi,[rbp-40]
       mov       rax,[rbp-0D0]
       call      rax
       mov       [rbp-58],rax
       mov       rdx,[rbp-58]
       mov       rsi,[rbp-48]
       mov       rdi,7BC87698BD40
       xor       ecx,ecx
       call      qword ptr [7BC8768FE310]; System.Threading.Interlocked.CompareExchange[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.__Canon, System.__Canon)
       test      rax,rax
       jne       short M61_L04
       mov       rdi,7BC8769AC320
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-58]
       add       rsp,110
       pop       rbp
       ret
M61_L04:
       mov       rdi,7BC8769AC324
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M61_L00
M61_L05:
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rdi,[rax]
       mov       rsi,[rbp-50]
       call      qword ptr [7BC8765158D8]
       mov       [rbp-0E8],rax
       mov       rsi,[rbp-0E8]
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rdi,[rax]
       call      qword ptr [7BC8765158C0]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       [rbp-60],rax
       cmp       qword ptr [rbp-60],0
       je        short M61_L06
       mov       rdi,7BC8769AC328
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-60]
       add       rsp,110
       pop       rbp
       ret
M61_L06:
       mov       rsi,[rbp-50]
       mov       rdi,offset MT_System.RuntimeType+CompositeCacheEntry
       call      qword ptr [7BC876516838]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-68],rax
       cmp       qword ptr [rbp-68],0
       jne       near ptr M61_L07
       mov       rdi,offset MT_System.RuntimeType+CompositeCacheEntry
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C0],rax
       mov       rdi,[rbp-0C0]
       call      qword ptr [7BC8768FE3B8]
       mov       rax,[rbp-0C0]
       mov       [rbp-68],rax
       mov       rax,[rbp-50]
       mov       [rbp-0D8],rax
       mov       rdi,[rbp-0D8]
       mov       rsi,7BC8769AC330
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-0F0],rax
       mov       rdi,[rbp-0F0]
       mov       rsi,[rbp-68]
       mov       r11,7BC875650170
       call      qword ptr [r11]
       mov       rcx,[rbp-50]
       mov       rsi,[rbp-48]
       mov       rdx,[rbp-68]
       mov       rdi,7BC87698BD40
       call      qword ptr [7BC8768FE310]; System.Threading.Interlocked.CompareExchange[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.__Canon, System.__Canon)
       cmp       rax,[rbp-50]
       jne       near ptr M61_L15
       mov       rdi,7BC8769AC438
       call      CORINFO_HELP_COUNTPROFILE32
M61_L07:
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M61_L08
       mov       rax,[rbp-100]
       mov       [rbp-80],rax
       jmp       short M61_L09
M61_L08:
       mov       rdi,[rbp-38]
       mov       rsi,7BC876D00DF0
       call      qword ptr [7BC87651F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-80],rax
M61_L09:
       mov       rax,[rbp-80]
       mov       [rbp-88],rax
       mov       rdi,[rbp-40]
       mov       rax,[rbp-88]
       call      rax
       mov       [rbp-70],rax
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+10]
       mov       [rbp-108],rax
       cmp       qword ptr [rbp-108],0
       je        short M61_L10
       mov       rax,[rbp-108]
       mov       [rbp-90],rax
       jmp       short M61_L11
M61_L10:
       mov       rdi,[rbp-38]
       mov       rsi,7BC876992078
       call      qword ptr [7BC87651F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-90],rax
M61_L11:
       mov       rax,[rbp-90]
       mov       [rbp-98],rax
       mov       rdi,[rbp-68]
       mov       rax,[rbp-98]
       call      rax
       mov       [rbp-0A0],rax
       xor       eax,eax
       mov       [rbp-78],rax
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M61_L12
       mov       rax,[rbp-110]
       mov       [rbp-0A8],rax
       jmp       short M61_L13
M61_L12:
       mov       rdi,[rbp-38]
       mov       rsi,7BC876992128
       call      qword ptr [7BC87651F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M61_L13:
       mov       rdi,[rbp-0A8]
       mov       rsi,[rbp-0A0]
       mov       rdx,[rbp-70]
       mov       rcx,[rbp-78]
       call      qword ptr [7BC8768FE310]; System.Threading.Interlocked.CompareExchange[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.__Canon, System.__Canon)
       mov       [rbp-0B0],rax
       mov       rax,[rbp-0B0]
       mov       [rbp-0B8],rax
       cmp       qword ptr [rbp-0B0],0
       jne       short M61_L14
       mov       rdi,7BC8769AC43C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-0B8],rax
M61_L14:
       mov       rdi,7BC8769AC440
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0B8]
       add       rsp,110
       pop       rbp
       ret
M61_L15:
       mov       rdi,7BC8769AC444
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M61_L00
; Total bytes of code 1081
```
```assembly
; System.Reflection.MethodInvokerCommon.ValidateInvokeTarget(System.Object, System.Reflection.MethodBase)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       test      rbx,rbx
       je        short M62_L00
       mov       rdi,r15
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       mov       rdi,rax
       mov       rsi,rbx
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       test      eax,eax
       je        short M62_L01
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M62_L00:
       call      qword ptr [7BC876166950]
       mov       rbx,rax
       call      qword ptr [7BC8761704A8]
       mov       rsi,rax
       mov       rdi,rbx
       xor       edx,edx
       call      qword ptr [7BC876176B68]
       mov       rdi,rbx
       call      qword ptr [7BC87615D0B0]; CORINFO_HELP_THROW
       int       3
M62_L01:
       call      qword ptr [7BC8761704A0]
       mov       r14,rax
       call      qword ptr [7BC876166950]
       mov       r13,rax
       mov       rdi,r15
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       mov       r15,rax
       mov       rdi,rbx
       call      qword ptr [7BC87616CB10]; Precode of System.Object.GetType()
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,r14
       call      qword ptr [7BC87616F148]
       mov       rsi,rax
       mov       rdi,r13
       xor       edx,edx
       call      qword ptr [7BC876176B68]
       mov       rdi,r13
       call      qword ptr [7BC87615D0B0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 191
```
```assembly
; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       mov       rax,[r15+30]
       test      rax,rax
       jne       short M63_L00
       mov       rdi,r15
       call      qword ptr [7BC876176690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M63_L00:
       mov       r14,[rax+8]
       mov       r13,r14
       lea       rdi,[rbx+30]
       mov       rsi,r15
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+28]
       mov       rsi,r13
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       ecx,[r14+8]
       mov       [rbx+40],ecx
       lea       rcx,[rbx+44]
       lea       rsi,[rbx+38]
       lea       rdx,[rbx+20]
       mov       rdi,r13
       call      qword ptr [7BC8761769A8]; Precode of System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[r15+30]
       test      rsi,rsi
       jne       short M63_L01
       mov       rdi,r15
       call      qword ptr [7BC876176690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M63_L01:
       lea       rdi,[rbx+8]
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       rdi,r15
       call      qword ptr [7BC876176678]; Precode of System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       [rbx+3C],eax
       call      qword ptr [7BC8761668C0]
       mov       r15,rax
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [7BC87616AFF8]
       lea       rdi,[rbx+18]
       mov       rsi,r15
       call      qword ptr [7BC87615D0D8]; CORINFO_HELP_ASSIGN_REF
       nop
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 185
```
```assembly
; System.Reflection.MethodInvokerCommon.DetermineStrategy_ObjSpanArgs(InvokerStrategy ByRef, InvokeFunc_ObjSpanArgs ByRef, System.Reflection.MethodBase, Boolean, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       mov       [rbp-30],rsi
       mov       [rbp-38],rdx
       mov       rbx,rdi
       mov       r13d,r8d
       test      cl,cl
       jne       short M64_L03
       mov       r14,[rbp-38]
       mov       r15,[rbp-30]
       mov       [rbp-28],rbx
       test      byte ptr [rbx],1
       jne       short M64_L01
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       jne       short M64_L06
       mov       [rbp-30],r15
       mov       [rbp-38],r14
M64_L00:
       call      qword ptr [7BC876184BC8]
       test      eax,eax
       mov       r14,[rbp-38]
       mov       r15,[rbp-30]
       je        short M64_L04
M64_L01:
       call      qword ptr [7BC87615D608]
       cmp       byte ptr [rax],0
       jne       short M64_L02
       mov       rbx,[rbp-28]
       jmp       short M64_L03
M64_L02:
       movzx     esi,r13b
       mov       rdi,r14
       call      qword ptr [7BC876176940]; Precode of System.Reflection.InvokerEmitUtil.CreateInvokeDelegate_ObjSpanArgs(System.Reflection.MethodBase, Boolean)
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7BC87615D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rbx,[rbp-28]
M64_L03:
       or        dword ptr [rbx],2
       jmp       short M64_L05
M64_L04:
       mov       rbx,[rbp-28]
       or        dword ptr [rbx],1
M64_L05:
       add       rsp,20
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M64_L06:
       call      qword ptr [7BC87615D130]; CORINFO_HELP_POLL_GC
       mov       [rbp-30],r15
       mov       [rbp-38],r14
       jmp       short M64_L00
; Total bytes of code 177
```
```assembly
; System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(System.Object, System.Span`1<System.Object>, System.Reflection.BindingFlags)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       xorps     xmm8,xmm8
       movaps    [rbp-50],xmm8
       movaps    [rbp-40],xmm8
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-24],r8d
       mov       rbx,rdi
       mov       r13,rsi
       mov       r15,rdx
       mov       r14d,ecx
       test      byte ptr [rbx+38],20
       jne       short M65_L00
       mov       rdx,[rbx+30]
       lea       rsi,[rbx+18]
       lea       rdi,[rbx+38]
       mov       ecx,1
       call      qword ptr [7BC8761769D0]; Precode of System.Reflection.MethodInvokerCommon.DetermineStrategy_RefArgs(InvokerStrategy ByRef, InvokeFunc_RefArgs ByRef, System.Reflection.MethodBase, Boolean)
M65_L00:
       xorps     xmm0,xmm0
       movups    [rbp-48],xmm0
       movups    [rbp-38],xmm0
       xor       edx,edx
       jmp       short M65_L03
M65_L01:
       cmp       edx,r14d
       jae       short M65_L05
       mov       rdi,[r15+rax*8]
       cmp       [rdi],dil
       add       rdi,8
M65_L02:
       mov       [rsi],rdi
       inc       edx
M65_L03:
       cmp       edx,[rbx+40]
       jge       short M65_L04
       lea       rsi,[rbp-48]
       movsxd    rdi,edx
       lea       rsi,[rsi+rdi*8]
       mov       rdi,[rbx+20]
       cmp       edx,[rdi+8]
       jae       short M65_L05
       mov       eax,edx
       test      byte ptr [rdi+rax*4+10],1
       jne       short M65_L01
       cmp       edx,r14d
       jae       short M65_L05
       lea       rdi,[r15+rax*8]
       jmp       short M65_L02
M65_L04:
       mov       rax,[rbx+18]
       lea       rdx,[rbp-48]
       mov       rsi,r13
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       nop
       add       rsp,30
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M65_L05:
       call      qword ptr [7BC87615D0C8]
       int       3
       push      rax
       call      qword ptr [7BC8761690D8]
       mov       rsi,rax
       test      rsi,rsi
       jne       short M65_L06
       xor       eax,eax
       jmp       short M65_L07
M65_L06:
       mov       [rbp-50],rsi
       test      dword ptr [rbp-24],2000000
       sete      al
       movzx     eax,al
M65_L07:
       add       rsp,8
       ret
       push      rax
       call      qword ptr [7BC876166958]
       mov       rbx,rax
       mov       rdi,rbx
       mov       rsi,[rbp-50]
       call      qword ptr [7BC876176B70]
       mov       rdi,rbx
       call      qword ptr [7BC87615D0B0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 276
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
       push      rbp
       mov       rbp,rsp
       mov       rax,[rsi]
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M66_L01
M66_L00:
       test      rax,rax
       je        short M66_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M66_L01
       test      rax,rax
       je        short M66_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M66_L01
       test      rax,rax
       je        short M66_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M66_L01
       test      rax,rax
       je        short M66_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       jne       short M66_L00
M66_L01:
       mov       rax,rsi
       pop       rbp
       ret
M66_L02:
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       pop       rbp
       jmp       qword ptr [rax]
; Total bytes of code 88
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache..ctor()
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-20],xmm8
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rdi
       mov       rdi,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rdi,[rbp-10]
       call      qword ptr [7BC87651C270]; System.Object..ctor()
       mov       rax,[rbp-8]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Collections.Generic.Dictionary<System.String, Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-18],rax
       call      qword ptr [7BC8770A7960]; System.StringComparer.get_Ordinal()
       mov       [rbp-20],rax
       mov       rsi,[rbp-20]
       mov       rdi,[rbp-18]
       call      qword ptr [7BC8770A7978]; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       rax,[rbp-8]
       lea       rdi,[rax+10]
       mov       rsi,[rbp-18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-8]
       call      qword ptr [7BC87651C270]; System.Object..ctor()
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 153
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,10
       xor       eax,eax
       mov       [rsp+8],rax
       mov       rbx,rdi
       mov       rdi,rbx
       call      qword ptr [7BC876175BF0]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-18]
       mov       [rsp+8],rax
       mov       rax,[rsp+8]
       and       rax,0FFFFFFFFFFFFFFFE
       xor       ecx,ecx
       mov       [rsp+8],rcx
       add       rsp,10
       pop       rbx
       ret
; Total bytes of code 59
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.DynamicCompositeConstruction()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,offset MT_Digitemal.DynamicComparer.DynamicComparer<ComparisonBenchmarks+Item>
       mov       rdi,rbx
       mov       rsi,7FB2E48079E0
       xor       edx,edx
       xor       ecx,ecx
       call      qword ptr [7FB2E66A76C0]; Digitemal.DynamicComparer.DynamicComparer`1[[System.__Canon, System.Private.CoreLib]].CreateDynamicPath(System.String, Digitemal.DynamicComparer.NullOrdering, Boolean)
       mov       r15,rax
       cmp       [r15],r15b
       mov       rdi,rbx
       mov       rsi,7FB2E480AE40
       xor       edx,edx
       xor       ecx,ecx
       call      qword ptr [7FB2E66A76C0]; Digitemal.DynamicComparer.DynamicComparer`1[[System.__Canon, System.Private.CoreLib]].CreateDynamicPath(System.String, Digitemal.DynamicComparer.NullOrdering, Boolean)
       mov       r14,rax
       mov       rdi,rbx
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       movzx     r13d,byte ptr [r15+28]
       lea       rdi,[rbx+18]
       mov       rsi,r15
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+20]
       mov       rsi,r14
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+28],r13b
       mov       rax,rbx
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 134
```
```assembly
; Digitemal.DynamicComparer.DynamicComparer`1[[System.__Canon, System.Private.CoreLib]].CreateDynamicPath(System.String, Digitemal.DynamicComparer.NullOrdering, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,168
       lea       rbp,[rsp+190]
       vxorps    xmm8,xmm8,xmm8
       vmovdqu   ymmword ptr [rbp-0C0],ymm8
       vmovdqu   ymmword ptr [rbp-0A0],ymm8
       vmovdqu   ymmword ptr [rbp-80],ymm8
       vmovdqu   ymmword ptr [rbp-60],ymm8
       xor       eax,eax
       mov       [rbp-40],rax
       mov       [rbp-30],rdi
       mov       r15,rdi
       mov       rbx,rsi
       mov       r14d,edx
       mov       r13d,ecx
       cmp       r14d,2
       ja        near ptr M01_L60
       mov       rdi,[r15+30]
       mov       rdi,[rdi+8]
       mov       r12,[rdi+10]
       test      r12,r12
       je        near ptr M01_L04
M01_L00:
       test      rbx,rbx
       je        near ptr M01_L62
       mov       eax,[rbx+8]
       mov       [rbp-0A4],eax
       mov       edi,0C
       lea       ecx,[rax+1]
M01_L01:
       dec       ecx
       je        near ptr M01_L62
       movzx     edx,word ptr [rbx+rdi]
       cmp       edx,100
       jge       near ptr M01_L05
       mov       edx,edx
       mov       rsi,7FB2E4D11DC8
       test      byte ptr [rsi+rdx],80
       jne       near ptr M01_L61
M01_L02:
       mov       rdi,[r12+18]
       mov       rdi,[rdi]
       call      System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       [rbp-0D8],rax
       mov       rdi,7F93850009D8
       mov       rcx,[rdi]
       mov       rdi,7F93850009C8
       mov       rdx,[rdi]
       mov       [rbp-0E0],rdx
       test      rcx,rcx
       je        near ptr M01_L63
M01_L03:
       mov       rdx,[rbp-0E0]
       mov       [rbp-108],rdx
       mov       rax,[rbp-0D8]
       mov       [rbp-110],rax
       mov       [rbp-100],rcx
       test      rax,rax
       jne       near ptr M01_L06
       mov       edi,4
       call      qword ptr [7FB2E5B1FA98]
       int       3
M01_L04:
       mov       rdi,r15
       mov       rsi,7FB2E66E0580
       call      qword ptr [7FB2E5B1F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       r12,rax
       jmp       near ptr M01_L00
M01_L05:
       mov       esi,edx
       shr       esi,9
       mov       r8,7FB2E4D124B0
       movzx     esi,byte ptr [r8+rsi]
       shl       esi,6
       mov       r8d,edx
       shr       r8d,3
       and       r8d,3E
       add       esi,r8d
       mov       r8,7FB2E4D0FFE8
       movzx     esi,word ptr [r8+rsi]
       shl       esi,4
       and       edx,0F
       add       edx,esi
       mov       rsi,7FB2E4D18220
       movzx     edx,byte ptr [rsi+rdx]
       mov       rsi,7FB2E4D20BA0
       cmp       byte ptr [rsi+rdx],0
       jl        near ptr M01_L61
       jmp       near ptr M01_L02
M01_L06:
       mov       rsi,[rdx+10]
       mov       [rbp-118],rsi
       cmp       [rsi],sil
       mov       rdi,rax
       call      00007FB363EEB6D0
       mov       edi,eax
       test      edi,edi
       je        near ptr M01_L66
       and       edi,7FFFFFFF
       mov       rax,[rbp-118]
       mov       rsi,[rax+10]
       mov       rcx,rsi
       mov       esi,[rsi+8]
       dec       esi
       and       esi,edi
       cmp       esi,[rcx+8]
       jae       near ptr M01_L79
       mov       ecx,[rcx+rsi*4+10]
       cmp       ecx,0FFFFFFFF
       je        near ptr M01_L65
M01_L07:
       mov       rsi,[rax+18]
       mov       rdx,rsi
       cmp       ecx,[rdx+8]
       jae       near ptr M01_L79
       mov       r8d,ecx
       shl       r8,4
       mov       [rbp-44],edi
       cmp       [rdx+r8+10],edi
       jne       near ptr M01_L64
       cmp       ecx,[rsi+8]
       jae       near ptr M01_L79
       mov       [rbp-48],ecx
       mov       edx,ecx
       shl       rdx,4
       mov       rsi,[rsi+rdx+18]
       mov       rdi,rsi
       lea       rsi,[rbp-40]
       call      00007FB3640761F0
       mov       rcx,[rbp-110]
       cmp       rax,rcx
       jne       near ptr M01_L67
       mov       eax,[rbp-48]
M01_L08:
       mov       rdx,[rbp-40]
       cmp       eax,0FFFFFFFF
       setne     sil
       movzx     esi,sil
       xor       edi,edi
       mov       [rbp-40],rdi
       test      esi,esi
       je        near ptr M01_L70
       mov       rax,rdx
M01_L09:
       mov       [rbp-0E8],rax
       mov       rdi,[rax+8]
       mov       [rbp-0F0],rdi
       xor       edi,edi
       mov       [rbp-34],edi
       cmp       qword ptr [rbp-0F0],0
       je        near ptr M01_L23
       mov       rdi,[rbp-0F0]
       call      00007FB363EEC520
       test      eax,eax
       je        near ptr M01_L26
M01_L10:
       mov       dword ptr [rbp-34],1
       mov       rax,[rbp-0E8]
       mov       rcx,[rax+10]
       mov       [rbp-120],rcx
       cmp       [rcx],cl
       cmp       qword ptr [rcx+8],0
       je        near ptr M01_L28
       mov       rdx,[rcx+18]
       mov       [rbp-130],rdx
       mov       r8,[rdx]
       mov       [rbp-98],r8
       mov       rdi,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       r8,rdi
       jne       near ptr M01_L18
       lea       rdi,[rbx+0C]
       mov       [rbp-58],rdi
       mov       edi,15051505
       mov       esi,15051505
       mov       r11,[rbp-58]
       mov       r9d,[rbp-0A4]
       mov       r10d,r9d
       cmp       r10d,2
       jle       short M01_L12
M01_L11:
       add       r10d,0FFFFFFFC
       mov       eax,edi
       rol       eax,5
       add       edi,eax
       xor       edi,[r11]
       mov       eax,esi
       rol       eax,5
       add       esi,eax
       xor       esi,[r11+4]
       add       r11,8
       cmp       r10d,2
       jg        short M01_L11
M01_L12:
       test      r10d,r10d
       jle       short M01_L13
       mov       eax,esi
       rol       eax,5
       add       eax,esi
       mov       esi,eax
       xor       esi,[r11]
M01_L13:
       imul      eax,esi,5D588B65
       add       eax,edi
       xor       edi,edi
       mov       [rbp-58],rdi
M01_L14:
       mov       [rbp-4C],eax
       mov       rcx,[rbp-120]
       mov       rsi,[rcx+8]
       mov       edi,eax
       imul      rdi,[rcx+30]
       shr       rdi,20
       inc       rdi
       mov       r10d,[rsi+8]
       mov       r11d,r10d
       imul      rdi,r11
       shr       rdi,20
       cmp       edi,r10d
       jae       near ptr M01_L24
       mov       edi,edi
       lea       rsi,[rsi+rdi*4+10]
       mov       esi,[rsi]
       mov       rcx,[rcx+10]
       mov       [rbp-138],rcx
       xor       r10d,r10d
       mov       [rbp-50],r10d
       dec       esi
       mov       r11d,[rcx+8]
       mov       [rbp-0A0],r11d
       cmp       r11d,esi
       jbe       near ptr M01_L28
M01_L15:
       mov       esi,esi
       lea       rsi,[rsi+rsi*2]
       lea       rdi,[rcx+rsi*8+10]
       mov       [rbp-128],rdi
       cmp       [rdi+10],eax
       jne       near ptr M01_L22
       mov       rsi,[rdi]
       mov       rdx,offset MT_System.Collections.Generic.NonRandomizedStringEqualityComparer+OrdinalComparer
       cmp       [rbp-98],rdx
       jne       near ptr M01_L21
       cmp       rsi,rbx
       jne       short M01_L19
       mov       edx,1
M01_L16:
       test      edx,edx
       mov       rdx,[rbp-130]
       mov       rdi,[rbp-128]
       je        near ptr M01_L22
       add       rdi,8
M01_L17:
       test      rdi,rdi
       je        near ptr M01_L29
       mov       r12,[rdi]
       jmp       near ptr M01_L31
M01_L18:
       mov       rdi,rdx
       mov       rsi,rbx
       mov       r11,7FB2E4C506E8
       call      qword ptr [r11]
       mov       rdx,[rbp-130]
       jmp       near ptr M01_L14
M01_L19:
       test      rsi,rsi
       je        short M01_L20
       mov       r9d,[rbp-0A4]
       cmp       [rsi+8],r9d
       jne       short M01_L20
       lea       rdx,[rsi+0C]
       mov       [rbp-140],rdx
       mov       esi,[rsi+8]
       add       esi,esi
       mov       edx,esi
       lea       rsi,[rbx+0C]
       mov       rdi,[rbp-140]
       call      qword ptr [7FB2E5B17A68]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       mov       edx,eax
       jmp       near ptr M01_L16
M01_L20:
       xor       edx,edx
       jmp       near ptr M01_L16
M01_L21:
       mov       rdi,[rbp-130]
       mov       rdx,rbx
       mov       r11,7FB2E4C506F0
       call      qword ptr [r11]
       mov       edx,eax
       jmp       near ptr M01_L16
M01_L22:
       mov       esi,[rdi+14]
       mov       r10d,[rbp-50]
       inc       r10d
       mov       r11d,[rbp-0A0]
       cmp       r11d,r10d
       jb        short M01_L27
       cmp       r11d,esi
       mov       [rbp-50],r10d
       mov       eax,[rbp-4C]
       mov       rcx,[rbp-138]
       jbe       short M01_L28
       jmp       near ptr M01_L15
M01_L23:
       xor       edi,edi
       call      qword ptr [7FB2E6BAC2A0]
       int       3
M01_L24:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
M01_L25:
       jmp       short M01_L30
M01_L26:
       mov       rdi,[rbp-0F0]
       call      qword ptr [7FB2E6BAC330]
       jmp       near ptr M01_L10
M01_L27:
       call      qword ptr [7FB2E5B1F1F8]
       int       3
M01_L28:
       xor       edi,edi
       jmp       near ptr M01_L17
M01_L29:
       mov       rdi,[r12+18]
       mov       rdi,[rdi]
       call      System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [7FB2E66A7810]; Digitemal.DynamicComparer.Internal.PropertyPathResolver.Resolve(System.Type, System.String)
       mov       r12,rax
       mov       rax,[rbp-0E8]
       mov       rdi,[rax+10]
       mov       ecx,[rdi+38]
       sub       ecx,[rdi+40]
       cmp       ecx,80
       jl        short M01_L25
       mov       rdi,[rax+10]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5B5A710]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Clear()
M01_L30:
       mov       rdi,[rbp-0E8]
       mov       rdi,[rdi+10]
       cmp       [rdi],dil
       mov       rsi,rbx
       mov       rdx,r12
       mov       ecx,2
       call      qword ptr [7FB2E5B16688]; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryInsert(System.__Canon, System.__Canon, System.Collections.Generic.InsertionBehavior)
       nop
M01_L31:
       mov       rdi,[rbp-0F0]
       call      00007FB363EECCF0
       test      eax,eax
       jne       near ptr M01_L71
M01_L32:
       mov       r12,[r12+10]
       mov       rdi,r15
       call      System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdi,[rax+10]
       test      rdi,rdi
       je        short M01_L33
       mov       rcx,[rdi]
       test      rcx,rcx
       je        short M01_L33
       mov       rax,rcx
       jmp       short M01_L34
M01_L33:
       mov       rdi,rax
       call      qword ptr [7FB2E5EFCA08]; System.RuntimeType.InitializeCache()
M01_L34:
       cmp       [rax],al
       mov       [rbp-168],rax
       lea       rcx,[rax+40]
       mov       [rbp-170],rcx
       mov       rdx,[rcx]
       test      rdx,rdx
       jne       short M01_L35
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache+MemberInfoCache<System.Reflection.RuntimeMethodInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-180],rax
       lea       rdi,[rax+10]
       mov       rsi,[rbp-168]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-170]
       mov       rsi,[rbp-180]
       xor       edx,edx
       call      00007FB3640846A0
       mov       rdi,rax
       test      rdi,rdi
       cmove     rdi,[rbp-180]
       mov       rdx,rdi
M01_L35:
       cmp       [rdx],dl
       mov       [rbp-178],rdx
       lea       rdi,[rdx+20]
       mov       rsi,offset MT_System.Reflection.CerHashtable<System.String, System.Reflection.RuntimeMethodInfo[]>
       mov       rdx,7FB2E4807A30
       call      qword ptr [7FB2E5EFCE28]; System.Reflection.CerHashtable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].get_Item(System.__Canon)
       test      rax,rax
       jne       short M01_L36
       mov       rdi,[rbp-178]
       mov       rsi,7FB2E4807A30
       mov       edx,1
       xor       ecx,ecx
       call      qword ptr [7FB2E5EFCE40]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
M01_L36:
       mov       [rbp-158],rax
       mov       ecx,[rax+8]
       mov       [rbp-9C],ecx
       mov       esi,ecx
       xor       edi,edi
       mov       [rbp-88],rdi
       mov       [rbp-80],rdi
       mov       [rbp-78],edi
       mov       [rbp-74],esi
       xor       edx,edx
M01_L37:
       cmp       ecx,edx
       jle       short M01_L40
       cmp       edx,ecx
       jae       near ptr M01_L79
       mov       [rbp-0B0],rdx
       mov       r8,[rax+rdx*8+10]
       mov       [rbp-160],r8
       mov       esi,[r8+58]
       mov       edi,esi
       and       edi,2A
       cmp       edi,esi
       jne       short M01_L39
       cmp       dword ptr [rbp-78],0
       jne       near ptr M01_L72
       mov       [rbp-80],r8
M01_L38:
       mov       edi,[rbp-78]
       inc       edi
       mov       [rbp-78],edi
M01_L39:
       mov       rdx,[rbp-0B0]
       inc       edx
       mov       rdi,rdx
       mov       rax,[rbp-158]
       mov       ecx,[rbp-9C]
       jmp       short M01_L37
M01_L40:
       vmovdqu   xmm0,xmmword ptr [rbp-88]
       vmovdqu   xmmword ptr [rbp-70],xmm0
       mov       rdi,[rbp-78]
       mov       [rbp-60],rdi
       cmp       dword ptr [rbp-60],0
       je        near ptr M01_L52
       cmp       qword ptr [rbp-70],0
       jne       short M01_L42
       mov       rax,[rbp-68]
M01_L41:
       mov       rcx,rax
       mov       [rbp-150],rcx
       cmp       dword ptr [rbp-60],1
       jne       short M01_L43
       mov       [rbp-148],rax
       jmp       near ptr M01_L53
M01_L42:
       mov       rax,[rbp-70]
       cmp       dword ptr [rax+8],0
       jbe       near ptr M01_L79
       mov       rdi,[rbp-70]
       mov       rax,[rdi+10]
       jmp       short M01_L41
M01_L43:
       mov       eax,1
       cmp       dword ptr [rbp-60],1
       jle       short M01_L46
M01_L44:
       cmp       qword ptr [rbp-70],0
       jne       near ptr M01_L48
       mov       rdi,[rbp-68]
       mov       [rbp-0B8],rax
M01_L45:
       mov       rsi,rcx
       call      qword ptr [7FB2E6BAC888]
       test      eax,eax
       je        near ptr M01_L77
       mov       rdi,[rbp-0B8]
       inc       edi
       cmp       edi,[rbp-60]
       mov       rax,rdi
       mov       rcx,[rbp-150]
       jl        short M01_L44
M01_L46:
       cmp       dword ptr [rbp-60],0
       je        near ptr M01_L50
       cmp       dword ptr [rbp-60],1
       jne       short M01_L49
       mov       rdi,offset MT_System.Reflection.MethodInfo[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       rdi,rax
       mov       [rbp-188],rdi
       mov       rdx,[rbp-68]
       xor       esi,esi
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rdi,[rbp-188]
M01_L47:
       mov       esi,[rbp-60]
       call      qword ptr [7FB2E6BAC8B8]
       mov       rsi,rax
       mov       rdi,offset MT_System.Reflection.MethodInfo
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-148],rax
       jmp       short M01_L53
M01_L48:
       mov       rdi,[rbp-70]
       cmp       eax,[rdi+8]
       jae       near ptr M01_L79
       mov       rdi,[rbp-70]
       mov       [rbp-0B8],rax
       mov       rdi,[rdi+rax*8+10]
       jmp       near ptr M01_L45
M01_L49:
       lea       rsi,[rbp-70]
       mov       edx,[rbp-60]
       mov       rdi,7FB2E6BC9688
       call      qword ptr [7FB2E6497528]; System.Array.Resize[[System.__Canon, System.Private.CoreLib]](System.__Canon[] ByRef, Int32)
       mov       edi,[rbp-60]
       mov       [rbp-5C],edi
       mov       rdi,[rbp-70]
       jmp       short M01_L47
M01_L50:
       test      byte ptr [7FB2E6BC9D40],1
       je        near ptr M01_L78
M01_L51:
       mov       rdi,7F9385001850
       mov       rdi,[rdi]
       jmp       near ptr M01_L47
M01_L52:
       xor       eax,eax
       mov       [rbp-148],rax
M01_L53:
       mov       rdi,offset MT_System.Type[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-0C8],rax
       lea       rdi,[rax+10]
       mov       rsi,r12
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Reflection.RuntimeMethodInfo
       mov       r12,[rbp-148]
       cmp       [r12],rdi
       jne       near ptr M01_L57
       mov       rdi,r12
       mov       rsi,[rbp-0C8]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5F652A0]; System.Reflection.RuntimeMethodInfo.MakeGenericMethod(System.Type[])
       mov       r12,rax
M01_L54:
       mov       rdi,offset MT_System.Object[]
       mov       esi,3
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-0D0],rax
       lea       rdi,[rax+10]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_Digitemal.DynamicComparer.NullOrdering
       call      CORINFO_HELP_NEWSFAST
       mov       [rax+8],r14d
       mov       rbx,[rbp-0D0]
       lea       rdi,[rbx+18]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Boolean
       call      CORINFO_HELP_NEWSFAST
       mov       [rax+8],r13b
       lea       rdi,[rbx+20]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [r12],rdi
       jne       short M01_L58
       mov       rdi,r12
       mov       r8,rbx
       xor       esi,esi
       xor       edx,edx
       xor       ecx,ecx
       xor       r9d,r9d
       call      qword ptr [7FB2E5F65258]; System.Reflection.RuntimeMethodInfo.Invoke(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
M01_L55:
       mov       rcx,rax
       test      rcx,rcx
       je        short M01_L56
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M01_L56
       mov       rsi,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rcx,rax
M01_L56:
       mov       rax,rcx
       jmp       short M01_L59
M01_L57:
       mov       rdi,r12
       mov       rsi,[rbp-0C8]
       mov       rax,[r12]
       mov       rax,[rax+60]
       call      qword ptr [rax+38]
       mov       r12,rax
       jmp       near ptr M01_L54
M01_L58:
       mov       rdi,r12
       mov       r8,rbx
       xor       esi,esi
       xor       edx,edx
       xor       ecx,ecx
       xor       r9d,r9d
       mov       rax,[r12]
       mov       rax,[rax+58]
       call      qword ptr [rax+30]
       jmp       short M01_L55
M01_L59:
       add       rsp,168
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M01_L60:
       mov       rdi,offset MT_System.ArgumentOutOfRangeException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       edi,1DF
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E66A7720]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L61:
       add       rdi,2
       jmp       near ptr M01_L01
M01_L62:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       edi,3C1
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       r15,rax
       mov       edi,32B
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,rbx
       call      qword ptr [7FB2E649E190]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M01_L63:
       mov       rdi,offset MT_System.Runtime.CompilerServices.ConditionalWeakTable<System.Type, Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache>+CreateValueCallback
       call      CORINFO_HELP_NEWSFAST
       mov       rcx,rax
       mov       [rbp-0F8],rcx
       mov       rsi,7F93850009D0
       mov       rsi,[rsi]
       mov       rdi,rcx
       mov       rdx,offset Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c.<GetResolved>b__8_0(System.Type)
       call      qword ptr [7FB2E5B16E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,7F93850009D8
       mov       rsi,[rbp-0F8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-0F8]
       mov       rax,rcx
       mov       rcx,rax
       jmp       near ptr M01_L03
M01_L64:
       mov       [rbp-48],ecx
       mov       rcx,[rbp-110]
       jmp       short M01_L67
M01_L65:
       mov       rcx,[rbp-110]
       jmp       short M01_L69
M01_L66:
       mov       rcx,[rbp-110]
       jmp       short M01_L69
M01_L67:
       mov       rsi,[rbp-118]
       mov       rdi,[rsi+18]
       mov       eax,[rbp-48]
       cmp       eax,[rdi+8]
       jae       near ptr M01_L79
       shl       rax,4
       mov       eax,[rdi+rax+14]
       cmp       eax,0FFFFFFFF
       jne       short M01_L68
       mov       rax,rsi
       jmp       short M01_L69
M01_L68:
       mov       ecx,eax
       mov       rax,rsi
       mov       edi,[rbp-44]
       jmp       near ptr M01_L07
M01_L69:
       xor       esi,esi
       mov       [rbp-40],rsi
       mov       eax,0FFFFFFFF
       jmp       near ptr M01_L08
M01_L70:
       mov       rsi,rcx
       mov       rax,[rbp-100]
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       rdx,rax
       mov       rsi,[rbp-110]
       mov       rdi,[rbp-108]
       call      qword ptr [7FB2E66A7990]; System.Runtime.CompilerServices.ConditionalWeakTable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAddLocked(System.__Canon, System.__Canon)
       jmp       near ptr M01_L09
M01_L71:
       mov       edi,eax
       mov       rsi,[rbp-0F0]
       call      qword ptr [7FB2E6BAC3D8]
       jmp       near ptr M01_L32
M01_L72:
       cmp       dword ptr [rbp-78],1
       jne       short M01_L75
       cmp       dword ptr [rbp-74],2
       jge       short M01_L74
       mov       dword ptr [rbp-74],4
M01_L73:
       movsxd    rsi,dword ptr [rbp-74]
       mov       rdi,offset MT_System.Reflection.MethodInfo[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-88],rax
       mov       rdi,[rbp-88]
       mov       rdx,[rbp-80]
       xor       esi,esi
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       jmp       short M01_L76
M01_L74:
       jmp       short M01_L73
M01_L75:
       mov       esi,[rbp-74]
       cmp       esi,[rbp-78]
       jne       short M01_L76
       mov       r9d,[rbp-74]
       add       r9d,r9d
       mov       [rbp-8C],r9d
       lea       rsi,[rbp-88]
       mov       edx,r9d
       mov       rdi,7FB2E6BC9688
       call      qword ptr [7FB2E6497528]; System.Array.Resize[[System.__Canon, System.Private.CoreLib]](System.__Canon[] ByRef, Int32)
       mov       esi,[rbp-8C]
       mov       [rbp-74],esi
M01_L76:
       movsxd    rsi,dword ptr [rbp-78]
       mov       rdi,[rbp-88]
       mov       rdx,[rbp-160]
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       jmp       near ptr M01_L38
M01_L77:
       mov       rdi,[rbp-150]
       call      qword ptr [7FB2E6BAC8A0]
       mov       rdi,rax
       call      CORINFO_HELP_THROW
       int       3
M01_L78:
       mov       rdi,offset MT_System.Array+EmptyArray<System.Reflection.MethodInfo>
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M01_L51
M01_L79:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       push      rax
       test      rdi,rdi
       jne       short M01_L81
M01_L80:
       xor       edi,edi
       jmp       short M01_L82
M01_L81:
       mov       rax,offset MT_System.Reflection.TargetInvocationException
       cmp       [rdi],rax
       jne       short M01_L80
M01_L82:
       test      rdi,rdi
       jne       short M01_L83
       xor       eax,eax
       jmp       short M01_L84
M01_L83:
       mov       [rbp-0C0],rdi
       mov       rdi,[rbp-0C0]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5B17A08]
       test      rax,rax
       setne     al
       movzx     eax,al
M01_L84:
       add       rsp,8
       ret
       push      rax
       mov       rdi,[rbp-0C0]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5B17A08]
       mov       rdi,rax
       call      qword ptr [7FB2E66A7750]
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7FB2E66A7768]
       call      CORINFO_HELP_RETHROW
       int       3
       push      rax
       cmp       dword ptr [rbp-34],0
       je        short M01_L86
       cmp       qword ptr [rbp-0F0],0
       jne       short M01_L85
       xor       edi,edi
       call      qword ptr [7FB2E6BAC2A0]
       int       3
M01_L85:
       mov       rdi,[rbp-0F0]
       call      00007FB363EECCF0
       test      eax,eax
       je        short M01_L86
       mov       edi,eax
       mov       rsi,[rbp-0F0]
       call      qword ptr [7FB2E6BAC3D8]
M01_L86:
       nop
       add       rsp,8
       ret
; Total bytes of code 3278
```
```assembly
; System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       push      rbp
       mov       rbp,rsp
       test      dil,2
       jne       short M02_L01
       mov       rax,[rdi+20]
       add       rax,10
       mov       rax,[rax]
M02_L00:
       test      rax,rax
       je        short M02_L02
       pop       rbp
       ret
M02_L01:
       mov       rax,rdi
       and       rax,0FFFFFFFFFFFFFFFD
       add       rax,8
       mov       rax,[rax]
       jmp       short M02_L00
M02_L02:
       pop       rbp
       jmp       qword ptr [7FB2E5B15C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
; Total bytes of code 51
```
```assembly
; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,88
       lea       rbp,[rsp+0B0]
       mov       rdx,rsi
       mov       [rbp-8C],rdx
       mov       rsi,rdi
       mov       [rbp-94],rsi
       xor       edi,edi
       mov       [rbp-9C],rdi
       mov       ecx,0FFFFFFFF
       mov       [rbp-84],ecx
       xor       r8d,r8d
       mov       [rbp-0A4],r8
       lea       rdi,[rbp-80]
       call      qword ptr [7FB2E575D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdx,[rbp-8C]
       mov       rsi,[rbp-94]
       mov       rdi,[rbp-9C]
       mov       ecx,[rbp-84]
       mov       r8,[rbp-0A4]
       call      qword ptr [rax]
       mov       rbx,rax
       lea       rdi,[rbp-80]
       call      qword ptr [7FB2E575D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,rbx
       add       rsp,88
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 162
```
```assembly
; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       mov       rbp,rsp
       cmp       rdx,8
       jb        near ptr M04_L05
       cmp       rdi,rsi
       je        near ptr M04_L04
       cmp       rdx,10
       jae       short M04_L00
       add       rdx,0FFFFFFFFFFFFFFF8
       mov       rax,[rdi]
       sub       rax,[rsi]
       mov       rdi,[rdi+rdx]
       sub       rdi,[rsi+rdx]
       or        rax,rdi
       sete      al
       movzx     eax,al
       jmp       near ptr M04_L09
M04_L00:
       xor       eax,eax
       add       rdx,0FFFFFFFFFFFFFFF0
       je        short M04_L03
       movups    xmm0,[rdi]
       movups    xmm1,[rsi]
       pcmpeqb   xmm0,xmm1
       pmovmskb  ecx,xmm0
       cmp       ecx,0FFFF
       jne       short M04_L02
M04_L01:
       add       rax,10
       cmp       rdx,rax
       jbe       short M04_L03
       movups    xmm0,[rdi+rax]
       movups    xmm1,[rsi+rax]
       pcmpeqb   xmm0,xmm1
       pmovmskb  ecx,xmm0
       cmp       ecx,0FFFF
       je        short M04_L01
M04_L02:
       xor       eax,eax
       pop       rbp
       ret
M04_L03:
       movups    xmm0,[rdi+rdx]
       movups    xmm1,[rsi+rdx]
       pcmpeqb   xmm0,xmm1
       pmovmskb  eax,xmm0
       cmp       eax,0FFFF
       jne       short M04_L02
M04_L04:
       mov       eax,1
       pop       rbp
       ret
M04_L05:
       cmp       rdx,4
       jb        short M04_L06
       add       rdx,0FFFFFFFFFFFFFFFC
       mov       eax,[rdi]
       sub       eax,[rsi]
       mov       edi,[rdi+rdx]
       sub       edi,[rsi+rdx]
       or        eax,edi
       sete      al
       movzx     eax,al
       jmp       short M04_L09
M04_L06:
       xor       eax,eax
       mov       rcx,rdx
       and       rcx,2
       je        short M04_L07
       movzx     eax,word ptr [rdi]
       movzx     r8d,word ptr [rsi]
       sub       eax,r8d
M04_L07:
       test      dl,1
       je        short M04_L08
       movzx     edx,byte ptr [rdi+rcx]
       movzx     ecx,byte ptr [rsi+rcx]
       sub       edx,ecx
       or        eax,edx
M04_L08:
       test      eax,eax
       sete      al
       movzx     eax,al
M04_L09:
       pop       rbp
       ret
; Total bytes of code 236
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver.Resolve(System.Type, System.String)
       push      rbp
       sub       rsp,170
       lea       rbp,[rsp+170]
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-170],xmm8
       mov       rax,0FFFFFFFFFFFFFEE0
M05_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm8
       vmovdqa   xmmword ptr [rbp+rax-30],xmm8
       vmovdqa   xmmword ptr [rbp+rax-20],xmm8
       add       rax,30
       jne       short M05_L00
       mov       [rbp-40],rax
       mov       [rbp-30],rdi
       mov       [rbp-38],rsi
       mov       dword ptr [rbp-130],3E8
       mov       rdi,[rbp-38]
       mov       esi,2E
       xor       edx,edx
       cmp       [rdi],edi
       call      qword ptr [7FB2E66A7D20]; System.String.Split(Char, System.StringSplitOptions)
       mov       [rbp-90],rax
       mov       rax,7F93850009E8
       mov       rax,[rax]
       mov       [rbp-98],rax
       mov       rax,[rbp-90]
       mov       [rbp-0A0],rax
       mov       rax,[rbp-90]
       mov       [rbp-0A8],rax
       mov       rax,[rbp-98]
       mov       [rbp-0B0],rax
       cmp       qword ptr [rbp-98],0
       jne       short M05_L01
       mov       rdi,7FB2E66D8FF8
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,offset MT_System.Func<System.String, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-118],rax
       mov       rdi,[rbp-118]
       xor       esi,esi
       mov       rdx,offset System.String.IsNullOrWhiteSpace(System.String)
       mov       rcx,7FB2E4C4D140
       call      qword ptr [7FB2E5B172B8]; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       mov       rsi,[rbp-118]
       mov       rdi,7F93850009E8
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-118]
       mov       [rbp-0B0],rax
M05_L01:
       mov       rax,[rbp-0A0]
       mov       [rbp-0B8],rax
       mov       rdx,[rbp-0B0]
       mov       rsi,[rbp-0A8]
       mov       rdi,7FB2E66D7DC0
       call      qword ptr [7FB2E66A7AC8]; System.Linq.Enumerable.Any[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       test      eax,eax
       je        near ptr M05_L02
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-110],rax
       mov       edi,28F
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-138],rax
       mov       edi,459
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-140],rax
       mov       rdi,[rbp-138]
       mov       rdx,[rbp-140]
       mov       rsi,[rbp-38]
       call      qword ptr [7FB2E649C8D0]; System.String.Concat(System.String, System.String, System.String)
       mov       [rbp-148],rax
       mov       edi,32B
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-150],rax
       mov       rsi,[rbp-148]
       mov       rdx,[rbp-150]
       mov       rdi,[rbp-110]
       call      qword ptr [7FB2E649E190]
       mov       rdi,[rbp-110]
       call      CORINFO_HELP_THROW
       int       3
M05_L02:
       mov       rdi,offset MT_System.Collections.Generic.List<System.Func<System.Object, System.Object>>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C0],rax
       mov       rdi,[rbp-0C0]
       call      qword ptr [7FB2E649E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-0C0]
       mov       [rbp-40],rax
       mov       rdi,offset MT_System.Collections.Generic.List<System.Reflection.PropertyInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C8],rax
       mov       rdi,[rbp-0C8]
       call      qword ptr [7FB2E649E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-0C8]
       mov       [rbp-48],rax
       mov       rax,[rbp-30]
       mov       [rbp-50],rax
       mov       rax,[rbp-50]
       mov       [rbp-58],rax
       mov       rax,[rbp-0B8]
       mov       [rbp-60],rax
       xor       eax,eax
       mov       [rbp-64],eax
       jmp       near ptr M05_L06
M05_L03:
       mov       rax,[rbp-60]
       mov       ecx,[rbp-64]
       cmp       ecx,[rax+8]
       jae       near ptr M05_L08
       mov       edx,ecx
       lea       rax,[rax+rdx*8+10]
       mov       rax,[rax]
       mov       [rbp-70],rax
       mov       rdi,[rbp-50]
       mov       rsi,[rbp-70]
       mov       rdx,[rbp-38]
       call      qword ptr [7FB2E66A7D38]; Digitemal.DynamicComparer.Internal.PropertyPathResolver.ResolveProperty(System.Type, System.String, System.String)
       mov       [rbp-78],rax
       mov       rdi,[rbp-48]
       mov       rsi,[rbp-78]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5C069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       mov       rdi,7FB2E4802050
       mov       rsi,7FB2E4807AD8
       call      qword ptr [7FB2E66A7D50]; System.Linq.Expressions.Expression.Parameter(System.Type, System.String)
       mov       [rbp-80],rax
       mov       rax,[rbp-78]
       mov       [rbp-120],rax
       mov       rdi,[rbp-120]
       mov       rsi,7FB2E66D9000
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-120]
       mov       rax,[rbp-120]
       mov       rax,[rax]
       mov       rax,[rax+40]
       call      qword ptr [rax+38]
       mov       [rbp-0D0],rax
       mov       rax,[rbp-80]
       mov       [rbp-0D8],rax
       mov       rax,[rbp-0D0]
       mov       [rbp-0E0],rax
       cmp       qword ptr [rbp-0D0],0
       jne       short M05_L04
       mov       rdi,7FB2E66D9108
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-50]
       mov       [rbp-0E0],rax
M05_L04:
       mov       rdi,[rbp-0D8]
       mov       rsi,[rbp-0E0]
       call      qword ptr [7FB2E66A7D68]; System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression, System.Type)
       mov       [rbp-158],rax
       mov       rdi,[rbp-158]
       mov       rsi,[rbp-78]
       call      qword ptr [7FB2E66A7D80]; System.Linq.Expressions.Expression.Property(System.Linq.Expressions.Expression, System.Reflection.PropertyInfo)
       mov       [rbp-160],rax
       mov       rdi,[rbp-160]
       mov       rsi,7FB2E4802050
       call      qword ptr [7FB2E66A7D68]; System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression, System.Type)
       mov       [rbp-88],rax
       mov       rdi,offset MT_System.Linq.Expressions.ParameterExpression[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-0E8],rax
       mov       rdi,[rbp-0E8]
       mov       rdx,[rbp-80]
       xor       esi,esi
       call      qword ptr [7FB2E5B157A0]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rdx,[rbp-0E8]
       mov       rsi,[rbp-88]
       mov       rdi,7FB2E66D81F0
       call      qword ptr [7FB2E66A7B40]; System.Linq.Expressions.Expression.Lambda[[System.__Canon, System.Private.CoreLib]](System.Linq.Expressions.Expression, System.Linq.Expressions.ParameterExpression[])
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7FB2E66A7D98]; System.Linq.Expressions.Expression`1[[System.__Canon, System.Private.CoreLib]].Compile()
       mov       [rbp-168],rax
       mov       rsi,[rbp-168]
       mov       rdi,[rbp-40]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5C069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       mov       rax,[rbp-78]
       mov       [rbp-128],rax
       mov       rdi,[rbp-128]
       mov       rsi,7FB2E66D9110
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-128]
       mov       rax,[rbp-128]
       mov       rax,[rax]
       mov       rax,[rax+50]
       call      qword ptr [rax+10]
       mov       [rbp-58],rax
       mov       rdi,[rbp-58]
       call      qword ptr [7FB2E66A7690]; System.Nullable.GetUnderlyingType(System.Type)
       mov       [rbp-0F0],rax
       mov       rax,[rbp-0F0]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F0],0
       jne       short M05_L05
       mov       rdi,7FB2E66D9218
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-58]
       mov       [rbp-0F8],rax
M05_L05:
       mov       rdi,7FB2E66D921C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0F8]
       mov       [rbp-50],rax
       mov       eax,[rbp-64]
       inc       eax
       mov       [rbp-64],eax
M05_L06:
       mov       eax,[rbp-130]
       dec       eax
       mov       [rbp-130],eax
       cmp       dword ptr [rbp-130],0
       jg        short M05_L07
       lea       rdi,[rbp-130]
       mov       esi,0F3
       call      CORINFO_HELP_PATCHPOINT
M05_L07:
       mov       rax,[rbp-60]
       mov       eax,[rax+8]
       cmp       eax,[rbp-64]
       jg        near ptr M05_L03
       mov       rdi,7FB2E66D9220
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,[rbp-40]
       cmp       [rdi],edi
       call      qword ptr [7FB2E649E898]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].ToArray()
       mov       [rbp-100],rax
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-108],rax
       mov       rdi,[rbp-48]
       cmp       [rdi],edi
       call      qword ptr [7FB2E649E898]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].ToArray()
       mov       [rbp-170],rax
       mov       rcx,[rbp-170]
       mov       rsi,[rbp-100]
       mov       rdx,[rbp-58]
       mov       rdi,[rbp-108]
       call      qword ptr [7FB2E66A7DB0]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath..ctor(System.Func`2<System.Object,System.Object>[], System.Type, System.Reflection.PropertyInfo[])
       mov       rax,[rbp-108]
       add       rsp,170
       pop       rbp
       ret
M05_L08:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 1412
```
```assembly
; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].TryInsert(System.__Canon, System.__Canon, System.Collections.Generic.InsertionBehavior)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,48
       lea       rbp,[rsp+70]
       mov       [rbp-30],rdi
       mov       rbx,rdi
       mov       r15,rsi
       mov       r14,rdx
       mov       r13d,ecx
       test      r15,r15
       je        near ptr M06_L09
       cmp       qword ptr [rbx+8],0
       jne       short M06_L00
       mov       rdi,rbx
       xor       esi,esi
       call      qword ptr [7FB2E577ED58]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Initialize(Int32)
M06_L00:
       mov       r12,[rbx+10]
       mov       rax,[rbx+18]
       mov       [rbp-58],rax
       mov       rdi,[rbx]
       call      qword ptr [7FB2E5761110]
       mov       rdi,[rbp-58]
       mov       r11,rax
       mov       rsi,r15
       call      qword ptr [rax]
       mov       [rbp-34],eax
       xor       ecx,ecx
       mov       [rbp-38],ecx
       mov       rdi,[rbx+8]
       mov       edx,eax
       imul      rdx,[rbx+30]
       shr       rdx,20
       inc       rdx
       mov       esi,[rdi+8]
       mov       r8d,esi
       imul      rdx,r8
       shr       rdx,20
       cmp       edx,esi
       jae       near ptr M06_L12
       mov       edx,edx
       lea       rdx,[rdi+rdx*4+10]
       mov       [rbp-60],rdx
       mov       esi,[rdx]
       dec       esi
       mov       r8d,[r12+8]
       mov       [rbp-4C],r8d
       cmp       r8d,esi
       ja        short M06_L03
       mov       r8d,[rbp-4C]
M06_L01:
       mov       r13d,[rbx+40]
       test      r13d,r13d
       jle       near ptr M06_L06
       mov       edi,[rbx+3C]
       mov       r9d,edi
       cmp       edi,r8d
       jae       near ptr M06_L12
       lea       rdi,[rdi+rdi*2]
       mov       edi,[r12+rdi*8+24]
       neg       edi
       add       edi,0FFFFFFFD
       mov       [rbx+3C],edi
       dec       r13d
       mov       [rbx+40],r13d
       jmp       near ptr M06_L08
M06_L02:
       mov       r9,[rbp-68]
       mov       esi,[r9+14]
       mov       ecx,[rbp-38]
       inc       ecx
       mov       r8d,[rbp-4C]
       mov       [rbp-38],ecx
       cmp       r8d,ecx
       jb        near ptr M06_L11
       cmp       r8d,esi
       jbe       short M06_L01
       mov       eax,[rbp-34]
M06_L03:
       mov       edi,esi
       lea       rsi,[rdi+rdi*2]
       mov       [rbp-48],rsi
       lea       r9,[r12+rsi*8+10]
       mov       [rbp-68],r9
       cmp       [r9+10],eax
       jne       short M06_L02
       mov       rdi,[rbx]
       call      qword ptr [7FB2E5761000]
       mov       rsi,[rbp-48]
       mov       rsi,[r12+rsi*8+10]
       mov       rdi,[rbp-58]
       mov       r11,rax
       mov       rdx,r15
       call      qword ptr [rax]
       test      eax,eax
       je        short M06_L02
       cmp       r13b,1
       je        short M06_L04
       cmp       r13b,2
       je        near ptr M06_L10
       xor       eax,eax
       add       rsp,48
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M06_L04:
       mov       r9,[rbp-68]
       lea       rdi,[r9+8]
       mov       rsi,r14
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
M06_L05:
       mov       eax,1
       add       rsp,48
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M06_L06:
       mov       edi,[rbx+38]
       mov       r13d,edi
       cmp       r8d,r13d
       jne       short M06_L07
       call      qword ptr [7FB2E57798B8]; Precode of System.Collections.HashHelpers.ExpandPrime(Int32)
       mov       esi,eax
       mov       rdi,rbx
       xor       edx,edx
       call      qword ptr [7FB2E577ED78]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
       mov       rdi,[rbx+8]
       mov       r12d,[rbp-34]
       mov       esi,r12d
       imul      rsi,[rbx+30]
       shr       rsi,20
       inc       rsi
       mov       eax,[rdi+8]
       mov       ecx,eax
       imul      rsi,rcx
       shr       rsi,20
       cmp       esi,eax
       jae       near ptr M06_L12
       mov       esi,esi
       lea       rdx,[rdi+rsi*4+10]
       mov       rax,rdx
       mov       [rbp-60],rax
M06_L07:
       lea       edi,[r13+1]
       mov       [rbx+38],edi
       mov       r12,[rbx+10]
       mov       r9d,r13d
M06_L08:
       cmp       r9d,[r12+8]
       jae       near ptr M06_L12
       mov       [rbp-3C],r9d
       mov       edi,r9d
       lea       rdi,[rdi+rdi*2]
       lea       r13,[r12+rdi*8+10]
       mov       eax,[rbp-34]
       mov       [r13+10],eax
       mov       rdx,[rbp-60]
       mov       edi,[rdx]
       dec       edi
       mov       [r13+14],edi
       mov       rdi,r13
       mov       rsi,r15
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       lea       rdi,[r13+8]
       mov       rsi,r14
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       r13d,[rbp-3C]
       inc       r13d
       mov       r15,[rbp-60]
       mov       [r15],r13d
       inc       dword ptr [rbx+44]
       cmp       dword ptr [rbp-38],64
       jbe       near ptr M06_L05
       mov       rdi,[rbp-58]
       call      qword ptr [7FB2E5769808]
       test      rax,rax
       je        near ptr M06_L05
       mov       esi,[r12+8]
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [7FB2E577ED78]; Precode of System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].Resize(Int32, Boolean)
       jmp       near ptr M06_L05
M06_L09:
       mov       edi,4
       call      qword ptr [7FB2E5770A40]
       int       3
M06_L10:
       mov       rdi,[rbx]
       call      qword ptr [7FB2E5760878]
       mov       rdi,rax
       mov       rsi,r15
       call      qword ptr [7FB2E5782F68]
       int       3
M06_L11:
       call      qword ptr [7FB2E5770B58]
       int       3
M06_L12:
       call      qword ptr [7FB2E575D0C8]
       int       3
; Total bytes of code 690
```
```assembly
; System.RuntimeType.InitializeCache()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rax
       mov       rbx,rdi
       lea       rdi,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r15,rax
       mov       rdi,rsp
       mov       [rbp-58],rdi
       mov       rdi,rbp
       mov       [rbp-48],rdi
       cmp       qword ptr [rbx+10],0
       jne       near ptr M07_L06
       mov       [rbp-78],rbx
       mov       [rbp-30],rbx
       mov       rdi,[rbp-30]
       test      rdi,rdi
       jne       near ptr M07_L12
       xor       esi,esi
M07_L00:
       lea       rdi,[rbp-30]
       mov       edx,1
       mov       rax,7FB2E5B55BE0
       mov       [rbp-60],rax
       lea       rax,[M07_L01]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       mov       rax,7FB364111020
       call      rax
M07_L01:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M07_L02
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M07_L02:
       mov       rdi,[rbp-68]
       mov       [r15+8],rdi
       mov       rbx,rax
       mov       r14,[rbp-78]
       lea       rdi,[r14+10]
       xor       eax,eax
       lock cmpxchg [rdi],rbx
       test      rax,rax
       je        near ptr M07_L14
       mov       rdi,7FB2E6C27308
       call      CORINFO_HELP_COUNTPROFILE32
       mov       [rbp-78],r14
       mov       [rbp-38],r14
       mov       rdi,[rbp-38]
       test      rdi,rdi
       jne       near ptr M07_L13
       xor       esi,esi
M07_L03:
       lea       rdi,[rbp-38]
       mov       rdx,rbx
       mov       rax,7FB2E5B55C40
       mov       [rbp-60],rax
       lea       rax,[M07_L04]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       call      qword ptr [7FB2E5B55C60]
M07_L04:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M07_L05
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M07_L05:
       mov       rdi,[rbp-68]
       mov       [r15+8],rdi
       mov       rbx,[rbp-78]
M07_L06:
       mov       rdi,[rbx+10]
       mov       rsi,[rdi]
       mov       r15,rsi
       test      r15,r15
       je        short M07_L07
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [r15],rdi
       jne       near ptr M07_L16
M07_L07:
       test      r15,r15
       jne       near ptr M07_L11
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       xor       edi,edi
       mov       [r15+98],edi
       lea       rdi,[r15+8]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      00007FB36410F050
       mov       r14,rax
       test      r14,r14
       jne       short M07_L08
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFCA50]; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|46_0(System.RuntimeType)
       mov       r14,rax
M07_L08:
       mov       rax,[r14+8]
       test      rax,rax
       jne       short M07_L09
       mov       rdi,r14
       call      qword ptr [7FB2E5EFCDE0]; System.ModuleHandle.GetModuleType(System.Reflection.RuntimeModule)
       mov       r13,rax
       lea       rdi,[r14+8]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,r13
M07_L09:
       cmp       rax,rbx
       sete      dil
       mov       [r15+9C],dil
       mov       rdi,[rbx+10]
       mov       rsi,r15
       xor       edx,edx
       call      00007FB3640C5C40
       mov       rbx,rax
       test      rbx,rbx
       je        short M07_L10
       mov       rdi,offset MT_System.RuntimeType+RuntimeTypeCache
       cmp       [rbx],rdi
       jne       short M07_L17
M07_L10:
       test      rbx,rbx
       je        short M07_L15
       mov       rdi,7FB2E6C2730C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       r15,rbx
M07_L11:
       mov       rdi,7FB2E6C27310
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,r15
       add       rsp,58
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M07_L12:
       mov       rsi,[rdi+18]
       jmp       near ptr M07_L00
M07_L13:
       mov       rsi,[rdi+18]
       jmp       near ptr M07_L03
M07_L14:
       mov       rdi,7FB2E6C27318
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rbx,r14
       jmp       near ptr M07_L06
M07_L15:
       mov       rdi,7FB2E6C27314
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       short M07_L11
M07_L16:
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
M07_L17:
       mov       rsi,rax
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       int       3
; Total bytes of code 659
```
```assembly
; System.Reflection.CerHashtable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].get_Item(System.__Canon)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       push      rax
       lea       rbp,[rsp+30]
       mov       rbx,rdx
       mov       r15,[rdi]
       test      r15,r15
       je        near ptr M08_L11
       test      rbx,rbx
       je        short M08_L00
       mov       rdi,offset MT_System.String
       cmp       [rbx],rdi
       jne       short M08_L00
       mov       rdi,rbx
       call      qword ptr [7FB2E5B166B8]; System.String.GetNonRandomizedHashCode()
       jmp       short M08_L01
M08_L00:
       mov       rsi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [rbx],rsi
       jne       near ptr M08_L08
       mov       rdi,[rbx+50]
       mov       rsi,rdi
       sar       rsi,20
       xor       edi,esi
       mov       rsi,[rbx+38]
       mov       rsi,[rsi+18]
       mov       rax,rsi
       sar       rax,20
       xor       esi,eax
       call      qword ptr [7FB2E66AC708]; System.HashCode.Combine[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](Int32, Int32)
M08_L01:
       mov       edx,eax
       not       eax
       test      edx,edx
       cmovl     edx,eax
       mov       r14,[r15+8]
       mov       r13d,[r14+8]
       mov       eax,edx
       cdq
       idiv      r13d
       mov       r12d,edx
       cmp       r12d,r13d
       jae       near ptr M08_L12
       mov       esi,r12d
       mov       r13,[r14+rsi*8+10]
       test      r13,r13
       je        near ptr M08_L11
M08_L02:
       mov       rsi,offset MT_System.String
       cmp       [r13],rsi
       jne       short M08_L04
       cmp       r13,rbx
       jne       short M08_L09
M08_L03:
       mov       rax,[r15+10]
       cmp       r12d,[rax+8]
       jae       near ptr M08_L12
       mov       ecx,r12d
       mov       rax,[rax+rcx*8+10]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M08_L04:
       mov       rdi,r13
       mov       rsi,rbx
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+10]
M08_L05:
       test      eax,eax
       jne       short M08_L03
M08_L06:
       inc       r12d
       mov       r13d,[r14+8]
       cmp       r13d,r12d
       jle       short M08_L10
M08_L07:
       cmp       r12d,r13d
       jae       short M08_L12
       mov       eax,r12d
       mov       r13,[r14+rax*8+10]
       test      r13,r13
       je        short M08_L11
       jmp       short M08_L02
M08_L08:
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+40]
       call      qword ptr [rax+18]
       jmp       near ptr M08_L01
M08_L09:
       mov       rsi,rbx
       mov       rdi,offset MT_System.String
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rsi,rax
       test      rsi,rsi
       je        short M08_L06
       mov       edx,[r13+8]
       cmp       edx,[rsi+8]
       jne       short M08_L06
       lea       rdi,[r13+0C]
       mov       edx,[r13+8]
       add       edx,edx
       add       rsi,0C
       call      qword ptr [7FB2E5B17A68]; System.SpanHelpers.SequenceEqual(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M08_L05
M08_L10:
       sub       r12d,r13d
       jmp       short M08_L07
M08_L11:
       xor       eax,eax
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M08_L12:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 383
```
```assembly
; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Populate(System.String, MemberListType, CacheType)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-28],rax
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       [rbp-30],rax
       mov       r15,rdi
       mov       rbx,rsi
       mov       r14d,edx
       mov       r13d,ecx
       test      rbx,rbx
       je        near ptr M09_L05
       mov       eax,[rbx+8]
       test      eax,eax
       je        near ptr M09_L05
       cmp       r13d,1
       jne       short M09_L00
       movzx     eax,word ptr [rbx+0C]
       cmp       eax,2E
       je        short M09_L00
       cmp       eax,2A
       jne       near ptr M09_L05
M09_L00:
       call      qword ptr [7FB2E575DB88]
       mov       rdi,[rax]
       mov       rsi,rbx
       cmp       [rdi],edi
       call      qword ptr [7FB2E5774E18]; Precode of System.Text.UTF8Encoding.GetByteCount(System.String)
       mov       ecx,eax
       cmp       ecx,400
       ja        short M09_L03
       mov       edi,ecx
       mov       rdx,rdi
       test      rdx,rdx
       je        short M09_L02
       mov       rax,rdx
       add       rax,0F
       and       rax,0FFFFFFFFFFFFFFF0
       neg       rax
       add       rax,rsp
       jb        short M09_L01
       xor       eax,eax
M09_L01:
       test      [rsp],esp
       sub       rsp,1000
       cmp       rsp,rax
       jae       short M09_L01
       mov       rsp,rax
       lea       rdx,[rsp]
M09_L02:
       jmp       short M09_L04
M09_L03:
       movsxd    rdi,ecx
       call      qword ptr [7FB2E5768C70]
       lea       rdx,[rax+10]
       mov       ecx,[rax+8]
M09_L04:
       mov       rdi,r15
       mov       rsi,rbx
       mov       r8d,r14d
       mov       r9d,r13d
       call      qword ptr [7FB2E577D748]; Precode of System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].GetListByName(System.String, System.Span`1<Byte>, MemberListType, CacheType)
       mov       [rbp-28],rax
       jmp       short M09_L06
M09_L05:
       mov       rsi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rsi,[rsi]
       xor       edx,edx
       xor       ecx,ecx
       mov       rdi,r15
       mov       r8d,r14d
       mov       r9d,r13d
       call      qword ptr [7FB2E577D748]; Precode of System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].GetListByName(System.String, System.Span`1<Byte>, MemberListType, CacheType)
       mov       [rbp-28],rax
M09_L06:
       lea       rsi,[rbp-28]
       mov       rdi,r15
       mov       rdx,rbx
       mov       ecx,r14d
       call      qword ptr [7FB2E577D750]; Precode of System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].Insert(System.__Canon[] ByRef, System.String, MemberListType)
       mov       rax,[rbp-28]
       lea       r8,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       r8,[r8]
       cmp       [rbp-30],r8
       je        short M09_L07
       call      qword ptr [7FB2E575D0D0]; CORINFO_HELP_FAIL_FAST
M09_L07:
       nop
       lea       rsp,[rbp-20]
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 307
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       push      rbp
       mov       rbp,rsp
       mov       eax,[rdi+8]
       cmp       rax,rsi
       jbe       short M10_L02
       lea       rax,[rdi+rsi*8+10]
       mov       rdi,[rdi]
       mov       rsi,[rdi+30]
       test      rdx,rdx
       je        short M10_L03
       cmp       rsi,[rdx]
       je        short M10_L00
       mov       rcx,offset MT_System.Object[]
       cmp       rdi,rcx
       jne       short M10_L01
M10_L00:
       mov       rdi,rax
       mov       rsi,rdx
       pop       rbp
       jmp       near ptr 00007FB364216340
M10_L01:
       mov       rdi,rax
       pop       rbp
       jmp       qword ptr [7FB2E64979D8]; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
M10_L02:
       call      qword ptr [7FB2E6BAC1F8]
       int       3
M10_L03:
       xor       ecx,ecx
       mov       [rax],rcx
       pop       rbp
       ret
; Total bytes of code 85
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       push      rbp
       mov       rbp,rsp
       test      rsi,rsi
       je        short M11_L00
       cmp       [rsi],rdi
       je        short M11_L00
       mov       rax,[rsi]
       mov       rax,[rax+10]
       cmp       rax,rdi
       jne       short M11_L02
M11_L00:
       mov       rax,rsi
       pop       rbp
       ret
M11_L01:
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M11_L00
       test      rax,rax
       je        short M11_L03
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M11_L00
       test      rax,rax
       je        short M11_L03
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M11_L00
       test      rax,rax
       je        short M11_L03
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M11_L00
M11_L02:
       test      rax,rax
       jne       short M11_L01
M11_L03:
       xor       esi,esi
       jmp       short M11_L00
; Total bytes of code 91
```
```assembly
; System.Array.Resize[[System.__Canon, System.Private.CoreLib]](System.__Canon[] ByRef, Int32)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+30]
       mov       [rbp-28],rdi
       mov       r15,rsi
       mov       ebx,edx
       test      ebx,ebx
       jl        near ptr M12_L04
       mov       r14,[r15]
       test      r14,r14
       je        short M12_L02
       cmp       [r14+8],ebx
       je        near ptr M12_L03
       call      qword ptr [7FB2E5761BF8]
       mov       rdi,rax
       mov       esi,ebx
       call      qword ptr [7FB2E575D178]; CORINFO_HELP_NEWARR_1_DIRECT
       mov       r13,rax
       lea       rdi,[r13+10]
       lea       rsi,[r14+10]
       mov       edx,[r14+8]
       cmp       ebx,edx
       cmovg     ebx,edx
       mov       edx,ebx
       shl       rdx,3
       cmp       rdx,4000
       jbe       short M12_L00
       call      qword ptr [7FB2E576C120]
       jmp       short M12_L01
M12_L00:
       call      qword ptr [7FB2E576C0F8]
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       je        short M12_L01
       call      qword ptr [7FB2E575D130]; CORINFO_HELP_POLL_GC
M12_L01:
       mov       rdi,r15
       mov       rsi,r13
       call      qword ptr [7FB2E575D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       jmp       short M12_L03
M12_L02:
       call      qword ptr [7FB2E5761BF8]
       mov       rdi,rax
       mov       esi,ebx
       call      qword ptr [7FB2E575D178]; CORINFO_HELP_NEWARR_1_DIRECT
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7FB2E575D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
M12_L03:
       nop
       add       rsp,10
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M12_L04:
       mov       edi,45
       mov       esi,0D
       call      qword ptr [7FB2E5770A58]
       int       3
; Total bytes of code 210
```
```assembly
; System.Reflection.RuntimeMethodInfo.MakeGenericMethod(System.Type[])
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+80]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-78],rdi
       mov       r15,rdi
       mov       rbx,rsi
       lea       rdi,[rbp-68]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r14,rax
       mov       rsi,rsp
       mov       [rbp-50],rsi
       mov       rsi,rbp
       mov       [rbp-40],rsi
       test      rbx,rbx
       je        near ptr M13_L13
       mov       r13d,[rbx+8]
       mov       esi,r13d
       mov       rdi,offset MT_System.RuntimeType[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-80],rax
       mov       rdi,[r15+50]
       call      00007FB364115B60
       test      eax,eax
       je        near ptr M13_L14
       xor       r12d,r12d
       test      r13d,r13d
       jle       short M13_L01
       mov       rdx,[rbp-80]
       cmp       [rdx+8],r13d
       jl        near ptr M13_L15
       mov       r12d,10
       mov       [rbp-6C],r13d
M13_L00:
       mov       rdx,[rbp-80]
       mov       rsi,[rbx+r12]
       test      rsi,rsi
       je        near ptr M13_L16
       mov       rdi,offset MT_System.RuntimeType
       cmp       [rsi],rdi
       jne       near ptr M13_L04
       lea       rdi,[rdx+r12]
       call      CORINFO_HELP_ASSIGN_REF
       add       r12,8
       mov       eax,[rbp-6C]
       dec       eax
       mov       [rbp-6C],eax
       jne       short M13_L00
M13_L01:
       xor       edi,edi
       mov       [rbp-30],rdi
       mov       rdi,[r15+50]
       lea       rsi,[rbp-30]
       mov       edx,1
       mov       rax,7FB2E5F68AE8
       mov       [rbp-58],rax
       lea       rax,[M13_L02]
       mov       [rbp-48],rax
       lea       rax,[rbp-68]
       mov       [r14+8],rax
       mov       byte ptr [r14+4],0
       mov       rax,7FB3641158A0
       call      rax
M13_L02:
       mov       byte ptr [r14+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M13_L03
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M13_L03:
       mov       rdi,[rbp-60]
       mov       [r14+8],rdi
       mov       rsi,[rbp-30]
       xor       edi,edi
       mov       [rbp-30],rdi
       mov       rdi,[rbp-80]
       call      qword ptr [7FB2E6B25AB8]; System.RuntimeType.SanityCheckGenericArguments(System.RuntimeType[], System.RuntimeType[])
       jmp       short M13_L07
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M13_L04:
       mov       esi,r13d
       mov       rdi,offset MT_System.Type[]
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       r14,rax
       xor       r12d,r12d
       cmp       [r14+8],r13d
       jl        near ptr M13_L12
       mov       r12d,10
M13_L05:
       mov       rsi,[rbx+r12]
       lea       rdi,[r14+r12]
       call      CORINFO_HELP_ASSIGN_REF
       add       r12,8
       dec       r13d
       jne       short M13_L05
M13_L06:
       mov       rdi,r15
       mov       rsi,r14
       call      qword ptr [7FB2E6BACEA0]
       jmp       short M13_L11
M13_L07:
       mov       r15,[rbp-78]
       mov       rdi,[r15+8]
       mov       rbx,[rdi+8]
       mov       rdi,[r15+50]
       mov       rsi,[r15+38]
       mov       rdx,[rbp-80]
       call      qword ptr [7FB2E649FAB0]; System.RuntimeMethodHandle.<GetStubIfNeeded>g__GetStubIfNeededWorker|47_0(System.RuntimeMethodHandleInternal, System.RuntimeType, System.RuntimeType[])
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E6497498]; System.RuntimeType.GetMethodBase(System.RuntimeType, System.RuntimeMethodHandleInternal)
       mov       rbx,rax
       test      rbx,rbx
       je        short M13_L08
       mov       rsi,offset MT_System.Reflection.RuntimeMethodInfo
       cmp       [rbx],rsi
       jne       short M13_L09
M13_L08:
       jmp       short M13_L10
M13_L09:
       mov       rsi,rax
       mov       rdi,offset MT_System.Reflection.MethodInfo
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       rbx,rax
       jmp       short M13_L08
M13_L10:
       mov       rax,rbx
M13_L11:
       add       rsp,58
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M13_L12:
       mov       edi,r12d
       mov       rsi,[rbx+rdi*8+10]
       cmp       r12d,[r14+8]
       jae       near ptr M13_L17
       mov       edi,r12d
       lea       rdi,[r14+rdi*8+10]
       call      CORINFO_HELP_ASSIGN_REF
       inc       r12d
       cmp       r13d,r12d
       jg        short M13_L12
       jmp       near ptr M13_L06
M13_L13:
       mov       edi,1A8B4
       mov       rsi,7FB2E4C44000
       call      qword ptr [7FB2E5B1EF40]
       mov       rdi,rax
       call      qword ptr [7FB2E6BAC2A0]
       int       3
M13_L14:
       mov       rdi,offset MT_System.InvalidOperationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FB2E6BACE70]
       mov       rdi,rax
       mov       rsi,r15
       call      qword ptr [7FB2E6BACE88]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E64946D8]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M13_L15:
       mov       rdx,[rbp-80]
       mov       edi,r12d
       mov       rsi,[rbx+rdi*8+10]
       test      rsi,rsi
       je        short M13_L16
       mov       rax,offset MT_System.RuntimeType
       cmp       [rsi],rax
       jne       near ptr M13_L04
       cmp       r12d,[rdx+8]
       jae       short M13_L17
       lea       rdi,[rdx+rdi*8+10]
       call      CORINFO_HELP_ASSIGN_REF
       inc       r12d
       cmp       r13d,r12d
       jg        short M13_L15
       jmp       near ptr M13_L01
M13_L16:
       xor       edi,edi
       call      qword ptr [7FB2E6BAC2A0]
       int       3
M13_L17:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       push      rax
       vzeroupper
       mov       rdx,rdi
       mov       rdi,[rbp-78]
       mov       rsi,[rbp-80]
       call      qword ptr [7FB2E6BACEB8]
       call      CORINFO_HELP_RETHROW
       int       3
; Total bytes of code 767
```
```assembly
; System.Reflection.RuntimeMethodInfo.Invoke(System.Object, System.Reflection.BindingFlags, System.Reflection.Binder, System.Object[], System.Globalization.CultureInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,208
       vzeroupper
       lea       rbp,[rsp+230]
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-1A0],xmm8
       vmovdqa   xmmword ptr [rbp-190],xmm8
       mov       rax,0FFFFFFFFFFFFFEB0
M14_L00:
       vmovdqa   xmmword ptr [rbp+rax-30],xmm8
       vmovdqa   xmmword ptr [rbp+rax-20],xmm8
       vmovdqa   xmmword ptr [rbp+rax-10],xmm8
       add       rax,30
       jne       short M14_L00
       mov       [rbp-2C],edx
       mov       [rbp-148],rcx
       mov       [rbp-158],r9
       mov       rbx,rdi
       mov       r14,rsi
       mov       r15,r8
M14_L01:
       lea       rdi,[rbp-100]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       [rbp-0C8],rax
       mov       rdi,rsp
       mov       [rbp-0E8],rdi
       mov       rdi,rbp
       mov       [rbp-0D8],rdi
       cmp       qword ptr [rbx+48],0
       jne       near ptr M14_L04
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-160],rax
       mov       rcx,[rbx+30]
       test      rcx,rcx
       jne       short M14_L02
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rcx,rax
M14_L02:
       mov       rcx,[rcx+8]
       mov       [rbp-218],rcx
       mov       [rbp-170],rcx
       mov       rax,[rbp-160]
       lea       rdi,[rax+30]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-160]
       lea       rdi,[rax+28]
       mov       rsi,[rbp-170]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-218]
       mov       ecx,[rcx+8]
       mov       rax,[rbp-160]
       mov       [rax+40],ecx
       lea       rcx,[rax+44]
       lea       rsi,[rax+38]
       lea       rdx,[rax+20]
       mov       rdi,[rbp-170]
       call      qword ptr [7FB2E5EFD2F0]; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[rbx+30]
       test      rsi,rsi
       jne       short M14_L03
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M14_L03:
       mov       rax,[rbp-160]
       lea       rdi,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD398]; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       rcx,[rbp-160]
       mov       [rcx+3C],eax
       mov       rdi,offset MT_System.Reflection.InvokerEmitUtil+InvokeFunc_RefArgs
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-168],rax
       lea       rdi,[rax+8]
       mov       rsi,[rbp-160]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       mov       rax,[rbp-168]
       mov       [rax+18],rdi
       mov       rcx,[rbp-160]
       lea       rdi,[rcx+18]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-160]
       call      CORINFO_HELP_ASSIGN_REF
M14_L04:
       mov       rdi,[rbx+48]
       test      dword ptr [rdi+3C],102
       jne       near ptr M14_L144
       test      byte ptr [rbx+5C],10
       je        near ptr M14_L145
M14_L05:
       test      r15,r15
       je        near ptr M14_L146
       mov       ecx,[r15+8]
M14_L06:
       mov       rdx,[rbx+30]
       test      rdx,rdx
       jne       short M14_L07
       mov       [rbp-30],ecx
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rdx,rax
       mov       ecx,[rbp-30]
M14_L07:
       mov       rdi,[rdx+8]
       cmp       [rdi+8],ecx
       jne       near ptr M14_L147
       cmp       ecx,4
       ja        near ptr M14_L148
       mov       edi,ecx
       lea       rcx,[7FB2E5BA70D8]
       mov       ecx,[rcx+rdi*4]
       lea       rdx,[M14_L01]
       add       rcx,rdx
       jmp       rcx
       cmp       qword ptr [rbx+48],0
       jne       near ptr M14_L10
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-180],rax
       mov       rcx,[rbx+30]
       test      rcx,rcx
       jne       short M14_L08
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rcx,rax
M14_L08:
       mov       rcx,[rcx+8]
       mov       [rbp-220],rcx
       mov       [rbp-190],rcx
       mov       rax,[rbp-180]
       lea       rdi,[rax+30]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-180]
       lea       rdi,[rax+28]
       mov       rsi,[rbp-190]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rcx,[rbp-220]
       mov       ecx,[rcx+8]
       mov       rax,[rbp-180]
       mov       [rax+40],ecx
       lea       rcx,[rax+44]
       lea       rsi,[rax+38]
       lea       rdx,[rax+20]
       mov       rdi,[rbp-190]
       call      qword ptr [7FB2E5EFD2F0]; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[rbx+30]
       test      rsi,rsi
       jne       short M14_L09
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD278]; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M14_L09:
       mov       rax,[rbp-180]
       lea       rdi,[rax+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD398]; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       rcx,[rbp-180]
       mov       [rcx+3C],eax
       mov       rdi,offset MT_System.Reflection.InvokerEmitUtil+InvokeFunc_RefArgs
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-188],rax
       lea       rdi,[rax+8]
       mov       rsi,[rbp-180]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       mov       rax,[rbp-188]
       mov       [rax+18],rdi
       mov       rcx,[rbp-180]
       lea       rdi,[rcx+18]
       mov       rsi,rax
       call      CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-180]
       call      CORINFO_HELP_ASSIGN_REF
M14_L10:
       mov       rbx,[rbx+48]
       mov       [rbp-198],rbx
       cmp       [rbx],bl
       vxorps    ymm2,ymm2,ymm2
       vmovdqu   ymmword ptr [rbp-58],ymm2
       vmovdqu   xmmword ptr [rbp-40],xmm2
       mov       r9d,[rbx+40]
       mov       r10d,r9d
       cmp       r10d,4
       ja        near ptr M14_L151
       mov       [rbp-104],r10d
       mov       [rbp-108],r9d
       test      byte ptr [rbx+38],2
       je        near ptr M14_L152
M14_L11:
       test      r15,r15
       jne       near ptr M14_L27
       xor       ecx,ecx
       xor       edx,edx
M14_L12:
       mov       [rbp-210],rcx
       mov       [rbp-10C],edx
       xor       esi,esi
       cmp       esi,edx
       jl        near ptr M14_L77
M14_L13:
       xor       edx,edx
       mov       [rbp-68],rdx
       mov       rbx,[rbp-198]
       mov       rax,[rbx+10]
       test      rax,rax
       je        near ptr M14_L173
       lea       rdx,[rbp-58]
       mov       ecx,[rbp-104]
       mov       rsi,r14
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       mov       r13,rax
M14_L14:
       mov       r14d,[rbp-104]
       mov       r12d,[rbp-108]
       xor       eax,eax
       mov       edx,[r15+8]
       mov       ecx,edx
       test      ecx,ecx
       jle       short M14_L15
       mov       [rbp-12C],ecx
       cmp       ecx,r12d
       jg        near ptr M14_L25
       jmp       short M14_L19
M14_L15:
       mov       rax,r13
       add       rsp,208
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M14_L16:
       lea       r12,[rdx+8]
       cmp       byte ptr [r12],0
       jne       short M14_L20
       xor       edx,edx
M14_L17:
       movsxd    rsi,dword ptr [rbp-0B4]
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
M14_L18:
       inc       eax
       cmp       [rbp-12C],eax
       jle       short M14_L15
M14_L19:
       lea       rdi,[rbp-38]
       mov       edx,eax
       cmp       byte ptr [rdi+rdx],0
       je        short M14_L18
       mov       r14,[rbx+20]
       cmp       eax,[r14+8]
       jae       near ptr M14_L181
       mov       edi,eax
       test      byte ptr [r14+rdi*4+10],4
       je        short M14_L22
       lea       rdi,[rbp-58]
       mov       [rbp-0B4],eax
       mov       edx,eax
       mov       rdx,[rdi+rdx*8]
       test      rdx,rdx
       je        short M14_L21
       mov       r14,[rdx]
       mov       edi,[r14]
       and       edi,0F0000
       cmp       edi,50000
       je        short M14_L16
       jmp       short M14_L17
M14_L20:
       mov       rdi,r14
       call      00007FB3640850C0
       mov       rdi,rax
       mov       esi,[r14+38]
       add       rsi,r12
       call      qword ptr [7FB2E66A5BA8]; System.Runtime.CompilerServices.CastHelpers.Box(System.Runtime.CompilerServices.MethodTable*, Byte ByRef)
       mov       rdx,rax
       jmp       near ptr M14_L17
M14_L21:
       xor       edx,edx
       jmp       near ptr M14_L17
M14_L22:
       lea       rdx,[rbp-58]
       mov       esi,eax
       mov       rdx,[rdx+rsi*8]
       mov       [rbp-0B4],eax
       movsxd    rsi,eax
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
       jmp       near ptr M14_L18
M14_L23:
       movsxd    rsi,dword ptr [rbp-0B4]
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
M14_L24:
       inc       eax
       mov       ecx,[rbp-12C]
       cmp       ecx,eax
       mov       [rbp-12C],ecx
       jle       near ptr M14_L15
M14_L25:
       cmp       eax,r12d
       jae       near ptr M14_L181
       lea       rdi,[rbp-38]
       mov       edx,eax
       cmp       byte ptr [rdi+rdx],0
       je        short M14_L24
       mov       rdi,[rbx+20]
       cmp       eax,[rdi+8]
       jae       near ptr M14_L181
       mov       edx,eax
       test      byte ptr [rdi+rdx*4+10],4
       je        short M14_L26
       cmp       eax,r14d
       jae       near ptr M14_L181
       lea       rdi,[rbp-58]
       mov       [rbp-0B4],eax
       mov       edx,eax
       mov       rdx,[rdi+rdx*8]
       test      rdx,rdx
       jne       near ptr M14_L174
       jmp       near ptr M14_L178
M14_L26:
       cmp       eax,r14d
       jae       near ptr M14_L181
       lea       rdx,[rbp-58]
       mov       esi,eax
       mov       rdx,[rdx+rsi*8]
       mov       [rbp-0B4],eax
       movsxd    rsi,eax
       mov       rdi,r15
       call      System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       eax,[rbp-0B4]
       jmp       near ptr M14_L24
M14_L27:
       lea       rcx,[r15+10]
       mov       [rbp-150],r15
       mov       edx,[r15+8]
       mov       r15,[rbp-150]
       jmp       near ptr M14_L12
M14_L28:
       xor       edi,edi
       jmp       near ptr M14_L79
M14_L29:
       mov       rsi,[rdi+18]
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       jmp       near ptr M14_L82
M14_L30:
       mov       rax,[rbp-1C8]
       mov       rcx,[rbp-1A8]
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M14_L86
M14_L31:
       mov       rax,[rbp-1C8]
       jmp       near ptr M14_L86
M14_L32:
       xor       edi,edi
       jmp       near ptr M14_L88
M14_L33:
       mov       esi,[r14+4]
       add       esi,0FFFFFFF0
       shr       rsi,3
       call      qword ptr [7FB2E6B25338]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M14_L38
M14_L34:
       mov       rsi,[r13]
       mov       r14,[rbp-118]
       mov       edx,[r14]
       and       edx,0F0000
       cmp       edx,50000
       jne       short M14_L37
       mov       rdx,[r14+30]
       mov       rdx,[rdx]
       cmp       [rdx],rsi
       jne       short M14_L37
       mov       byte ptr [rdi],1
       mov       esi,[r14+38]
       add       rdi,rsi
       mov       r12d,[r14+3C]
       lea       rsi,[r13+8]
       test      dword ptr [r14],1000000
       je        short M14_L36
       mov       edx,r12d
       cmp       rdx,4000
       ja        short M14_L35
       call      00007FB364080FB0
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M14_L38
       jmp       near ptr M14_L154
M14_L35:
       call      qword ptr [7FB2E6BAC9D8]
       jmp       short M14_L38
M14_L36:
       mov       edx,r12d
       call      qword ptr [7FB2E5B15800]; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M14_L38
M14_L37:
       mov       rsi,r14
       mov       rdx,r13
       call      qword ptr [7FB2E6BAD878]
M14_L38:
       mov       [rbp-68],r15
M14_L39:
       mov       r14d,1
       mov       edi,r14d
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M14_L75
M14_L40:
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       mov       byte ptr [rbp-80],0
       mov       rdi,[r11+18]
       mov       r13,7FB3640853B0
       call      r13
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       near ptr M14_L155
M14_L41:
       cmp       ebx,10
       jne       near ptr M14_L62
       mov       rdi,[r15+18]
       call      00007FB36410F320
       test      rax,rax
       jne       near ptr M14_L54
       xor       ebx,ebx
M14_L42:
       mov       [rbp-1E0],rbx
       mov       dword ptr [rbp-80],1
       mov       rdi,rbx
       mov       rsi,[rbp-68]
       mov       rdi,[rdi+18]
       test      rsi,rsi
       je        near ptr M14_L47
       mov       rax,[rsi]
       cmp       rax,rdi
       je        near ptr M14_L47
       mov       rcx,7F9385000038
       mov       r14,[rcx]
       add       r14,10
       rorx      rcx,rax,20
       xor       rcx,rdi
       mov       rdx,9E3779B97F4A7C15
       imul      rcx,rdx
       mov       edx,[r14]
       shrx      rcx,rcx,rdx
       xor       edx,edx
M14_L43:
       lea       r8d,[rcx+1]
       movsxd    r8,r8d
       lea       r8,[r8+r8*2]
       lea       r8,[r14+r8*8]
       mov       r9d,[r8]
       and       r9d,0FFFFFFFE
       cmp       [r8+8],rax
       jne       short M14_L44
       mov       r10,rdi
       xor       r10,[r8+10]
       cmp       r10,1
       jbe       near ptr M14_L55
M14_L44:
       test      r9d,r9d
       je        short M14_L45
       inc       edx
       add       ecx,edx
       and       ecx,[r14+4]
       cmp       edx,8
       jl        short M14_L43
M14_L45:
       mov       r10d,2
M14_L46:
       cmp       r10d,1
       je        short M14_L47
       test      r10d,r10d
       jne       near ptr M14_L56
       xor       esi,esi
M14_L47:
       mov       rax,rsi
M14_L48:
       test      rax,rax
       setne     dil
       movzx     edi,dil
       test      edi,edi
       je        near ptr M14_L59
       mov       rdi,[rbx+18]
       test      dil,2
       jne       near ptr M14_L57
       mov       edi,[rdi]
       and       edi,0C0000
       cmp       edi,40000
       sete      dil
       movzx     edi,dil
M14_L49:
       test      edi,edi
       je        near ptr M14_L52
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFD5D8]; System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        near ptr M14_L58
       mov       r14,[rbp-68]
       mov       [rbp-1E8],r14
       mov       r13,[rbx+18]
       xor       edi,edi
       mov       [rbp-90],rdi
       mov       rdi,r13
       lea       rsi,[rbp-90]
       mov       rax,7FB2E5B55668
       mov       [rbp-0F0],rax
       lea       rax,[M14_L50]
       mov       [rbp-0E0],rax
       lea       rax,[rbp-100]
       mov       r12,[rbp-0C8]
       mov       [r12+8],rax
       mov       byte ptr [r12+4],0
       mov       rax,7FB364109150
       call      rax
M14_L50:
       mov       byte ptr [r12+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M14_L51
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M14_L51:
       mov       rdi,[rbp-0F8]
       mov       [r12+8],rdi
       mov       rbx,[rbp-90]
       xor       edi,edi
       mov       [rbp-90],rdi
       cmp       [rbx],bl
       lea       rdi,[rbx+8]
       mov       rsi,r13
       mov       rdx,[rbp-1E8]
       call      qword ptr [7FB2E5B15890]
       mov       [rbp-68],rbx
       mov       r15,[rbp-1A8]
M14_L52:
       xor       ebx,ebx
M14_L53:
       test      ebx,ebx
       je        near ptr M14_L91
       cmp       ebx,1
       jne       near ptr M14_L73
       test      dword ptr [rbp-2C],10000
       jne       near ptr M14_L73
       mov       r13,[rbp-148]
       test      r13,r13
       je        near ptr M14_L72
       call      qword ptr [7FB2E6B261D8]; System.Type.get_DefaultBinder()
       cmp       rax,r13
       je        near ptr M14_L71
       mov       rdi,r13
       mov       rsi,[rbp-68]
       mov       rdx,r15
       mov       rcx,[rbp-158]
       mov       [rbp-148],r13
       mov       rax,[r13]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-68],rax
       mov       rdi,r15
       mov       rsi,[rbp-68]
       call      qword ptr [7FB2E4C4A480]; Precode of System.RuntimeType.IsInstanceOfType(System.Object)
       test      eax,eax
       je        near ptr M14_L70
       mov       rdi,r15
       call      qword ptr [7FB2E5EFD5D8]; System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        near ptr M14_L39
       mov       rdi,[rbp-68]
       mov       rsi,r15
       call      qword ptr [7FB2E6BAD8C0]
       mov       [rbp-68],rax
       jmp       near ptr M14_L39
M14_L54:
       mov       rdi,rax
       call      qword ptr [7FB2E5B15848]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rbx,rax
       mov       r15,[rbp-1A8]
       jmp       near ptr M14_L42
M14_L55:
       cmp       r9d,[r8]
       jne       near ptr M14_L45
       jmp       near ptr M14_L46
M14_L56:
       call      qword ptr [7FB2E5B1F7F8]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       jmp       near ptr M14_L48
M14_L57:
       xor       edi,edi
       jmp       near ptr M14_L49
M14_L58:
       mov       rdi,rbx
       mov       rsi,[rbp-68]
       call      qword ptr [7FB2E6BAD890]
       mov       [rbp-68],rax
       jmp       near ptr M14_L52
M14_L59:
       cmp       qword ptr [rbp-68],0
       jne       near ptr M14_L69
       mov       rdi,rbx
       cmp       [rdi],edi
       call      qword ptr [7FB2E5EFCF30]; System.RuntimeType.get_IsActualValueType()
       test      eax,eax
       je        near ptr M14_L52
       mov       rdi,rbx
       call      qword ptr [7FB2E4C4A2A0]; Precode of System.RuntimeType.get_IsByRefLike()
       test      eax,eax
       je        short M14_L61
M14_L60:
       mov       ebx,2
       jmp       near ptr M14_L53
M14_L61:
       mov       rdi,rbx
       xor       esi,esi
       call      qword ptr [7FB2E6BAD890]
       mov       [rbp-68],rax
       jmp       near ptr M14_L52
M14_L62:
       cmp       qword ptr [rbp-68],0
       jne       near ptr M14_L66
       mov       rdi,[r15+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       near ptr M14_L156
M14_L63:
       cmp       ebx,0F
       je        short M14_L65
       mov       rdi,[r15+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       near ptr M14_L157
M14_L64:
       cmp       ebx,1B
       je        short M14_L65
       mov       rdi,r15
       call      qword ptr [7FB2E5EFCF30]; System.RuntimeType.get_IsActualValueType()
       test      eax,eax
       je        near ptr M14_L52
       mov       rdi,r15
       call      qword ptr [7FB2E4C4A2A0]; Precode of System.RuntimeType.get_IsByRefLike()
       test      eax,eax
       jne       near ptr M14_L60
       mov       rdi,r15
       xor       esi,esi
       call      qword ptr [7FB2E6BAD890]
       mov       [rbp-68],rax
       jmp       near ptr M14_L52
M14_L65:
       mov       rdi,offset MT_System.IntPtr
       call      CORINFO_HELP_NEWSFAST
       xor       edi,edi
       mov       [rax+8],rdi
       mov       [rbp-68],rax
       jmp       near ptr M14_L52
M14_L66:
       mov       rdi,[r15+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       mov       r15,[rbp-1A8]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       near ptr M14_L158
M14_L67:
       cmp       ebx,0F
       je        short M14_L68
       mov       rdi,r15
       call      qword ptr [7FB2E4C4A328]; Precode of System.RuntimeType.get_IsEnum()
       test      eax,eax
       jne       short M14_L68
       mov       rdi,r15
       call      qword ptr [7FB2E5EF4918]; System.RuntimeType.GetCorElementType()
       mov       edi,3003FFC
       bt        edi,eax
       jb        short M14_L68
       mov       rdi,r15
       call      qword ptr [7FB2E5EF4918]; System.RuntimeType.GetCorElementType()
       cmp       eax,1B
       jne       short M14_L69
M14_L68:
       lea       rsi,[rbp-68]
       mov       rdi,r15
       call      qword ptr [7FB2E6BAD8A8]
       mov       ebx,eax
       jmp       near ptr M14_L53
M14_L69:
       mov       ebx,1
       jmp       near ptr M14_L53
M14_L70:
       lea       rdx,[rbp-80]
       lea       rsi,[rbp-68]
       mov       rdi,r15
       call      qword ptr [7FB2E6BAD8D8]
       mov       ebx,eax
       test      ebx,ebx
       mov       r15,[rbp-1A8]
       je        near ptr M14_L159
       jmp       short M14_L73
M14_L71:
       mov       [rbp-148],r13
       jmp       short M14_L73
M14_L72:
       mov       [rbp-148],r13
M14_L73:
       cmp       ebx,1
       je        near ptr M14_L165
       cmp       ebx,2
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       je        near ptr M14_L168
M14_L74:
       xor       edi,edi
M14_L75:
       mov       r12,[rbp-1B8]
       mov       [r12],dil
       mov       esi,[rbp-5C]
       mov       r8,[rbp-138]
M14_L76:
       mov       [rbp-5C],esi
       cmp       esi,[rbp-104]
       jae       near ptr M14_L181
       lea       rdi,[rbp-58]
       lea       rdi,[rdi+r8*8]
       mov       rsi,[rbp-68]
       call      CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       r12d,[rbp-5C]
       inc       r12d
       mov       edi,[rbp-10C]
       cmp       r12d,edi
       mov       edx,edi
       mov       esi,r12d
       mov       rcx,[rbp-210]
       jge       near ptr M14_L13
       mov       rbx,[rbp-198]
M14_L77:
       cmp       esi,edx
       jae       near ptr M14_L181
       mov       r8d,esi
       mov       [rbp-138],r8
       mov       rdi,[rcx+r8*8]
       mov       [rbp-68],rdi
       mov       rdi,[rbx+28]
       mov       [rbp-5C],esi
       cmp       esi,[rdi+8]
       jae       near ptr M14_L181
       mov       r11,[rdi+r8*8+10]
       mov       [rbp-1A8],r11
       mov       rdi,[rbp-68]
       mov       r12,7F9385000320
       cmp       rdi,[r12]
       jne       near ptr M14_L87
       mov       rdi,[rbx+30]
       mov       r12,[rdi]
       mov       r12,[r12+50]
       call      qword ptr [r12+10]
       mov       r12d,[rbp-5C]
       cmp       r12d,edx
       jae       near ptr M14_L181
       mov       rcx,[rbp-138]
       mov       rax,[rax+rcx*8]
       mov       [rbp-1C0],rax
       mov       rdi,rax
       mov       rdx,[rax]
       mov       rdx,[rdx+48]
       mov       [rbp-128],rdx
       call      qword ptr [rdx+8]
       mov       [rbp-228],rax
       test      byte ptr [7FB2E6AE0518],1
       je        near ptr M14_L153
M14_L78:
       mov       rdi,7F9385001860
       mov       rax,[rbp-228]
       cmp       rax,[rdi]
       je        near ptr M14_L163
       mov       rdi,[rbp-1C0]
       mov       rdx,[rbp-128]
       call      qword ptr [rdx+8]
       mov       rcx,[rbp-1A8]
       mov       rdi,[rcx+18]
       test      dil,2
       jne       near ptr M14_L28
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M14_L79:
       test      edi,edi
       je        near ptr M14_L86
       mov       [rbp-1C8],rax
       test      rax,rax
       je        near ptr M14_L31
       mov       [rbp-1D0],rcx
       mov       rdi,rcx
       mov       rsi,[rcx]
       mov       rsi,[rsi+68]
       call      qword ptr [rsi]
       test      eax,eax
       je        short M14_L81
M14_L80:
       mov       rdi,[rbp-1D0]
       mov       rax,[rdi]
       mov       rax,[rax+68]
       call      qword ptr [rax+8]
       mov       rdi,rax
       mov       [rbp-1D0],rax
       mov       rcx,[rax]
       mov       rcx,[rcx+68]
       call      qword ptr [rcx]
       test      eax,eax
       jne       short M14_L80
M14_L81:
       mov       rdi,[rbp-1D0]
       mov       rax,[rdi]
       mov       rax,[rax+98]
       call      qword ptr [rax+8]
       xor       edi,edi
       mov       [rbp-70],rdi
       test      rax,rax
       je        near ptr M14_L164
       mov       [rbp-78],rax
       mov       rdi,[rbp-78]
       test      rdi,rdi
       jne       near ptr M14_L29
       xor       esi,esi
       mov       [rbp-150],r15
       mov       [rbp-140],r14
M14_L82:
       lea       rdi,[rbp-78]
       lea       rdx,[rbp-70]
       xor       ecx,ecx
       mov       rax,7FB2E5B55FE0
       mov       [rbp-0F0],rax
       lea       rax,[M14_L83]
       mov       [rbp-0E0],rax
       lea       rax,[rbp-100]
       mov       r8,[rbp-0C8]
       mov       [r8+8],rax
       mov       byte ptr [r8+4],0
       mov       rax,7FB3641124D0
       call      rax
M14_L83:
       mov       rbx,[rbp-0C8]
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M14_L84
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M14_L84:
       mov       rdi,[rbp-0F8]
       mov       [rbx+8],rdi
       mov       rdi,[rbp-70]
       xor       eax,eax
       mov       [rbp-70],rax
       test      rdi,rdi
       jne       short M14_L85
       mov       rdi,7F9385000318
       mov       rdi,[rdi]
M14_L85:
       cmp       dword ptr [rdi+8],0
       jbe       near ptr M14_L181
       mov       r15,[rdi+10]
       mov       rdi,r15
       mov       rax,[r15]
       mov       rax,[rax+70]
       call      qword ptr [rax+30]
       test      eax,eax
       je        near ptr M14_L30
       mov       rdi,r15
       mov       rsi,[rbp-1C8]
       call      qword ptr [7FB2E6BAD860]
       mov       r15,rax
       mov       rax,r15
       mov       rcx,[rbp-1A8]
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
M14_L86:
       mov       [rbp-68],rax
       mov       eax,[rbp-108]
       cmp       r12d,eax
       jae       near ptr M14_L181
       lea       rdi,[rbp-38]
       mov       rdx,[rbp-138]
       mov       byte ptr [rdi+rdx],1
       mov       [rbp-5C],r12d
       mov       rbx,[rbp-198]
M14_L87:
       cmp       qword ptr [rbp-68],0
       jne       near ptr M14_L93
       mov       rdi,[rbx+20]
       mov       esi,[rbp-5C]
       cmp       esi,[rdi+8]
       jae       near ptr M14_L181
       mov       r8,[rbp-138]
       test      byte ptr [rdi+r8*4+10],2
       je        near ptr M14_L76
       mov       [rbp-5C],esi
       cmp       esi,[rbp-108]
       jae       near ptr M14_L181
       lea       r12,[rbp-38]
       add       r12,r8
       mov       [rbp-1B8],r12
       mov       rdi,[rbp-68]
       mov       r11,[rbp-1A8]
       mov       r13d,[r11+18]
       test      rdi,rdi
       setne     dil
       movzx     edi,dil
       test      edi,edi
       je        near ptr M14_L40
       mov       rdi,[r11+18]
       test      dil,2
       jne       near ptr M14_L32
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M14_L88:
       test      edi,edi
       je        near ptr M14_L74
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       mov       r13,[rbp-68]
       mov       [rbp-1D8],r13
       mov       rdi,[r11+18]
       mov       [rbp-118],rdi
       xor       r14d,r14d
       mov       [rbp-88],r14
       lea       rsi,[rbp-88]
       mov       r14,7FB2E5B55668
       mov       [rbp-0F0],r14
       lea       r14,[M14_L89]
       mov       [rbp-0E0],r14
       lea       r14,[rbp-100]
       mov       rax,[rbp-0C8]
       mov       [rax+8],r14
       mov       byte ptr [rax+4],0
       mov       r11,7FB364109150
       call      r11
M14_L89:
       mov       rbx,[rbp-0C8]
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M14_L90
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M14_L90:
       mov       rsi,[rbp-0F8]
       mov       [rbx+8],rsi
       mov       r15,[rbp-88]
       xor       esi,esi
       mov       [rbp-88],rsi
       cmp       [r15],r15b
       lea       rdi,[r15+8]
       mov       r13,[rbp-1D8]
       test      r13,r13
       jne       near ptr M14_L34
       mov       r14,[rbp-118]
       test      dword ptr [r14],1000000
       jne       near ptr M14_L33
       mov       esi,[r14+38]
       add       esi,[r14+3C]
       call      qword ptr [7FB2E5B157D0]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       jmp       near ptr M14_L38
M14_L91:
       mov       r14,[rbp-140]
M14_L92:
       movzx     edi,byte ptr [rbp-80]
       mov       r15,[rbp-150]
       jmp       near ptr M14_L75
M14_L93:
       mov       rdi,[rbp-68]
       call      qword ptr [7FB2E5EFD590]; System.Object.GetType()
       mov       r12,[rbp-1A8]
       cmp       rax,r12
       je        near ptr M14_L143
       mov       [rbp-150],r15
       mov       [rbp-140],r14
       mov       rdi,[r12+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-1A8]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       near ptr M14_L160
M14_L94:
       cmp       ebx,10
       jne       near ptr M14_L123
       mov       rdi,[r12+18]
       call      00007FB36410F320
       test      rax,rax
       jne       near ptr M14_L104
       xor       ebx,ebx
M14_L95:
       mov       [rbp-1F0],rbx
       mov       rdi,[rbp-68]
       call      qword ptr [7FB2E5EFD590]; System.Object.GetType()
       cmp       rax,rbx
       jne       near ptr M14_L123
       mov       rdi,rbx
       mov       r12,[rdi+18]
       test      r12b,2
       je        near ptr M14_L108
       call      qword ptr [7FB2E649C750]; System.RuntimeType.GetBaseType()
       test      rax,rax
       je        short M14_L97
M14_L96:
       mov       rdi,7FB2E4805C10
       cmp       rax,rdi
       je        near ptr M14_L107
       mov       rdi,rax
       call      qword ptr [7FB2E649C750]; System.RuntimeType.GetBaseType()
       test      rax,rax
       jne       short M14_L96
M14_L97:
       xor       edi,edi
M14_L98:
       test      edi,edi
       je        near ptr M14_L103
       mov       r15,[rbp-68]
       test      r15,r15
       jne       near ptr M14_L117
       mov       rdi,[rbx+18]
       test      dil,2
       jne       near ptr M14_L109
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M14_L99:
       test      edi,edi
       je        near ptr M14_L111
       mov       r15,[rbx+18]
       xor       edi,edi
       mov       [rbp-98],rdi
       mov       rdi,r15
       lea       rsi,[rbp-98]
       mov       rax,7FB2E5B55668
       mov       [rbp-0F0],rax
       lea       rax,[M14_L100]
       mov       [rbp-0E0],rax
       lea       rax,[rbp-100]
       mov       r12,[rbp-0C8]
       mov       [r12+8],rax
       mov       byte ptr [r12+4],0
       mov       rax,7FB364109150
       call      rax
M14_L100:
       mov       byte ptr [r12+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M14_L101
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M14_L101:
       mov       rsi,[rbp-0F8]
       mov       [r12+8],rsi
       mov       rbx,[rbp-98]
       xor       esi,esi
       mov       [rbp-98],rsi
       cmp       [rbx],bl
       lea       rdi,[rbx+8]
       test      dword ptr [r15],1000000
       jne       near ptr M14_L110
       mov       esi,[r15+38]
       add       esi,[r15+3C]
       call      qword ptr [7FB2E5B157D0]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
M14_L102:
       mov       [rbp-68],rbx
M14_L103:
       mov       ebx,[rbp-5C]
       mov       r15d,[rbp-108]
       cmp       ebx,r15d
       jae       near ptr M14_L181
       lea       rdi,[rbp-38]
       mov       r14,[rbp-138]
       mov       byte ptr [rdi+r14],1
       mov       esi,ebx
       mov       r8,r14
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M14_L76
M14_L104:
       test      al,2
       jne       near ptr M14_L161
       mov       rdi,[rax+20]
       add       rdi,10
       mov       rbx,[rdi]
M14_L105:
       test      rbx,rbx
       je        near ptr M14_L162
M14_L106:
       jmp       near ptr M14_L95
M14_L107:
       mov       edi,1
       jmp       near ptr M14_L98
M14_L108:
       mov       edi,[r12]
       and       edi,0C0000
       cmp       edi,40000
       sete      dil
       movzx     edi,dil
       jmp       near ptr M14_L98
M14_L109:
       xor       edi,edi
       jmp       near ptr M14_L99
M14_L110:
       mov       esi,[r15+4]
       add       esi,0FFFFFFF0
       shr       rsi,3
       call      qword ptr [7FB2E6B25338]; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       jmp       near ptr M14_L102
M14_L111:
       cmp       qword ptr [rbx+10],0
       je        short M14_L112
       mov       rdi,[rbx+10]
       mov       rax,[rdi]
       test      rax,rax
       je        short M14_L112
       jmp       short M14_L113
M14_L112:
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFCA08]; System.RuntimeType.InitializeCache()
M14_L113:
       mov       rsi,[rax+80]
       test      rsi,rsi
       je        short M14_L115
       mov       rdi,[rsi]
       mov       rax,offset MT_System.RuntimeType+CreateUninitializedCache
       cmp       rdi,rax
       je        short M14_L114
       mov       rax,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       rdi,rax
       jne       short M14_L115
       mov       rax,[rsi+10]
       test      rax,rax
       je        short M14_L115
       jmp       short M14_L116
M14_L114:
       mov       rax,rsi
       jmp       short M14_L116
M14_L115:
       mov       rsi,rbx
       mov       rdi,offset MT_System.RuntimeType+IGenericCacheEntry<System.RuntimeType+CreateUninitializedCache>
       call      qword ptr [7FB2E5EFF630]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
M14_L116:
       mov       rcx,[rax+8]
       mov       rdi,[rax+10]
       call      rcx
       mov       rbx,rax
       mov       r12,[rbp-0C8]
       jmp       near ptr M14_L102
M14_L117:
       add       r15,8
       cmp       qword ptr [rbx+10],0
       je        short M14_L118
       mov       rdi,[rbx+10]
       mov       rax,[rdi]
       test      rax,rax
       je        short M14_L118
       jmp       short M14_L119
M14_L118:
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFCA08]; System.RuntimeType.InitializeCache()
M14_L119:
       mov       rsi,[rax+80]
       test      rsi,rsi
       je        short M14_L121
       mov       rdi,[rsi]
       mov       rax,offset MT_System.RuntimeType+BoxCache
       cmp       rdi,rax
       je        short M14_L120
       mov       rax,offset MT_System.RuntimeType+CompositeCacheEntry
       cmp       rdi,rax
       jne       short M14_L121
       mov       rdi,[rsi+30]
       test      rdi,rdi
       je        short M14_L121
       jmp       short M14_L122
M14_L120:
       mov       rdi,rsi
       jmp       short M14_L122
M14_L121:
       mov       rsi,rbx
       mov       rdi,offset MT_System.RuntimeType+IGenericCacheEntry<System.RuntimeType+BoxCache>
       call      qword ptr [7FB2E5EFF630]; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
       mov       rdi,rax
M14_L122:
       mov       rsi,rbx
       mov       rdx,r15
       cmp       [rdi],edi
       call      qword ptr [7FB2E6BAD2A8]
       mov       rbx,rax
       mov       r12,[rbp-0C8]
       jmp       near ptr M14_L102
M14_L123:
       mov       ebx,[rbp-5C]
       cmp       ebx,[rbp-108]
       jae       near ptr M14_L181
       lea       r13,[rbp-38]
       mov       r14,[rbp-138]
       add       r13,r14
       mov       [rbp-1B0],r13
       mov       rsi,[rbp-68]
       mov       rdi,[r12+18]
       test      rsi,rsi
       je        near ptr M14_L128
       mov       rax,[rsi]
       cmp       rax,rdi
       je        near ptr M14_L128
       mov       rcx,7F9385000038
       mov       rcx,[rcx]
       add       rcx,10
       rorx      rdx,rax,20
       xor       rdx,rdi
       mov       r8,9E3779B97F4A7C15
       imul      rdx,r8
       mov       r8d,[rcx]
       shrx      rdx,rdx,r8
       xor       r8d,r8d
M14_L124:
       lea       r9d,[rdx+1]
       movsxd    r9,r9d
       lea       r9,[r9+r9*2]
       lea       r9,[rcx+r9*8]
       mov       r10d,[r9]
       and       r10d,0FFFFFFFE
       cmp       [r9+8],rax
       jne       short M14_L125
       mov       r11,rdi
       xor       r11,[r9+10]
       cmp       r11,1
       jbe       near ptr M14_L137
M14_L125:
       test      r10d,r10d
       je        short M14_L126
       inc       r8d
       add       edx,r8d
       and       edx,[rcx+4]
       cmp       r8d,8
       jl        short M14_L124
M14_L126:
       mov       r11d,2
M14_L127:
       cmp       r11d,1
       je        short M14_L128
       test      r11d,r11d
       jne       near ptr M14_L138
       xor       esi,esi
M14_L128:
       test      rsi,rsi
       setne     dil
       movzx     edi,dil
       test      edi,edi
       je        near ptr M14_L140
       mov       rdi,[r12+18]
       test      dil,2
       jne       near ptr M14_L139
       mov       edi,[rdi]
       and       edi,0F0000
       cmp       edi,50000
       sete      dil
       movzx     edi,dil
M14_L129:
       test      edi,edi
       je        near ptr M14_L135
       mov       rax,[rbp-68]
       mov       [rbp-1F8],rax
       mov       rcx,[r12+18]
       mov       [rbp-120],rcx
       xor       edi,edi
       mov       [rbp-0B0],rdi
       mov       rdi,rcx
       lea       rsi,[rbp-0B0]
       mov       rdx,7FB2E5B55668
       mov       [rbp-0F0],rdx
       lea       rdx,[M14_L130]
       mov       [rbp-0E0],rdx
       lea       rdx,[rbp-100]
       mov       r8,[rbp-0C8]
       mov       [r8+8],rdx
       mov       byte ptr [r8+4],0
       mov       rax,7FB364109150
       call      rax
M14_L130:
       mov       r12,[rbp-0C8]
       mov       byte ptr [r12+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M14_L131
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M14_L131:
       mov       rdi,[rbp-0F8]
       mov       [r12+8],rdi
       mov       r13,[rbp-0B0]
       xor       edi,edi
       mov       [rbp-0B0],rdi
       cmp       [r13],r13b
       lea       rdi,[r13+8]
       mov       rsi,[rbp-120]
       mov       rdx,[rbp-1F8]
       call      qword ptr [7FB2E5B15890]
       mov       [rbp-68],r13
M14_L132:
       mov       eax,1
       jmp       short M14_L136
M14_L133:
       mov       [rbp-148],r8
M14_L134:
       mov       eax,[rbp-0A4]
       cmp       eax,1
       je        near ptr M14_L169
       cmp       eax,2
       je        near ptr M14_L172
M14_L135:
       xor       eax,eax
M14_L136:
       mov       r13,[rbp-1B0]
       mov       [r13],al
       mov       esi,ebx
       mov       r8,r14
       mov       r14,[rbp-140]
       mov       r15,[rbp-150]
       jmp       near ptr M14_L76
M14_L137:
       cmp       r10d,[r9]
       jne       near ptr M14_L126
       jmp       near ptr M14_L127
M14_L138:
       call      qword ptr [7FB2E5B1F7F8]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       mov       rsi,rax
       jmp       near ptr M14_L128
M14_L139:
       xor       edi,edi
       jmp       near ptr M14_L129
M14_L140:
       mov       byte ptr [rbp-0A0],0
       lea       rdx,[rbp-0A0]
       lea       rsi,[rbp-68]
       mov       rdi,r12
       call      qword ptr [7FB2E6BAD8D8]
       test      eax,eax
       je        near ptr M14_L142
       mov       [rbp-0A4],eax
       cmp       eax,1
       jne       near ptr M14_L134
       test      dword ptr [rbp-2C],10000
       jne       near ptr M14_L134
       cmp       qword ptr [rbp-148],0
       je        near ptr M14_L134
       call      qword ptr [7FB2E6B261D8]; System.Type.get_DefaultBinder()
       mov       r8,[rbp-148]
       cmp       rax,r8
       je        near ptr M14_L133
       mov       rdi,r8
       mov       rsi,[rbp-68]
       mov       rdx,r12
       mov       rcx,[rbp-158]
       mov       [rbp-148],r8
       mov       rax,[r8]
       mov       rax,[rax+40]
       call      qword ptr [rax+30]
       mov       [rbp-68],rax
       mov       rdi,r12
       mov       rsi,[rbp-68]
       call      qword ptr [7FB2E4C4A480]; Precode of System.RuntimeType.IsInstanceOfType(System.Object)
       test      eax,eax
       je        short M14_L141
       mov       rdi,r12
       call      qword ptr [7FB2E5EFD5D8]; System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        near ptr M14_L132
       mov       rdi,[rbp-68]
       mov       rsi,r12
       call      qword ptr [7FB2E6BAD8C0]
       mov       [rbp-68],rax
       jmp       near ptr M14_L132
M14_L141:
       lea       rdx,[rbp-0A0]
       lea       rsi,[rbp-68]
       mov       rdi,r12
       call      qword ptr [7FB2E6BAD8D8]
       mov       edi,eax
       test      edi,edi
       mov       [rbp-0A4],edi
       jne       near ptr M14_L134
M14_L142:
       movzx     eax,byte ptr [rbp-0A0]
       jmp       near ptr M14_L136
M14_L143:
       mov       esi,[rbp-5C]
       mov       r8,[rbp-138]
       jmp       near ptr M14_L76
M14_L144:
       mov       rdi,rbx
       call      qword ptr [7FB2E6BAD020]
       int       3
M14_L145:
       mov       [rbp-140],r14
       mov       rdi,r14
       mov       rsi,rbx
       call      qword ptr [7FB2E6497888]; System.Reflection.MethodInvokerCommon.ValidateInvokeTarget(System.Object, System.Reflection.MethodBase)
       mov       r14,[rbp-140]
       jmp       near ptr M14_L05
M14_L146:
       xor       ecx,ecx
       mov       [rbp-30],ecx
       mov       ecx,[rbp-30]
       jmp       near ptr M14_L06
M14_L147:
       call      qword ptr [7FB2E6BAD038]
       int       3
M14_L148:
       mov       r12,[rbp-158]
       mov       r13,[rbp-148]
       cmp       qword ptr [rbx+48],0
       jne       near ptr M14_L180
       jmp       near ptr M14_L179
       cmp       qword ptr [rbx+48],0
       jne       short M14_L149
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,r13
       mov       rsi,rbx
       call      qword ptr [7FB2E5EFD260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,r13
       call      CORINFO_HELP_ASSIGN_REF
M14_L149:
       mov       rdi,[rbx+48]
       mov       rsi,r14
       mov       edx,[rbp-2C]
       cmp       [rdi],edi
       call      qword ptr [7FB2E6BAD050]
       mov       r13,rax
       jmp       near ptr M14_L15
       mov       r12,[rbp-158]
       mov       r13,[rbp-148]
       cmp       qword ptr [rbx+48],0
       jne       short M14_L150
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-178],rax
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [7FB2E5EFD260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-178]
       call      CORINFO_HELP_ASSIGN_REF
M14_L150:
       mov       rdi,[rbx+48]
       mov       rsi,r14
       mov       edx,[rbp-2C]
       mov       rcx,r13
       mov       r8,r15
       mov       r9,r12
       cmp       [rdi],edi
       call      qword ptr [7FB2E6BAD068]
       mov       r13,rax
       jmp       near ptr M14_L15
M14_L151:
       call      qword ptr [7FB2E5EF7C00]
       int       3
M14_L152:
       movzx     ecx,byte ptr [rbx+44]
       mov       rdx,[rbx+30]
       lea       rsi,[rbx+10]
       lea       rdi,[rbx+38]
       mov       r8d,1
       call      qword ptr [7FB2E5EFD4D0]; System.Reflection.MethodInvokerCommon.DetermineStrategy_ObjSpanArgs(InvokerStrategy ByRef, InvokeFunc_ObjSpanArgs ByRef, System.Reflection.MethodBase, Boolean, Boolean)
       jmp       near ptr M14_L11
M14_L153:
       mov       rdi,offset MT_System.DBNull
       call      System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       jmp       near ptr M14_L78
M14_L154:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M14_L38
M14_L155:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M14_L41
M14_L156:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M14_L63
M14_L157:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M14_L64
M14_L158:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M14_L67
M14_L159:
       mov       r14,[rbp-140]
       jmp       near ptr M14_L92
M14_L160:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M14_L94
M14_L161:
       mov       rdi,rax
       and       rdi,0FFFFFFFFFFFFFFFD
       add       rdi,8
       mov       rbx,[rdi]
       jmp       near ptr M14_L105
M14_L162:
       mov       rdi,rax
       call      qword ptr [7FB2E5B15C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       mov       rbx,rax
       jmp       near ptr M14_L106
M14_L163:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       call      qword ptr [7FB2E6BAD8F0]
       mov       r15,rax
       mov       edi,1A4EC
       mov       rsi,7FB2E4C44000
       call      qword ptr [7FB2E5B1EF40]
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,r14
       call      qword ptr [7FB2E649E190]
       mov       rdi,r14
       call      CORINFO_HELP_THROW
       int       3
M14_L164:
       mov       rdi,offset MT_System.ArgumentNullException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FB2E6BACED0]
       mov       rdx,rax
       mov       rdi,rbx
       xor       esi,esi
       call      qword ptr [7FB2E6BACEE8]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M14_L165:
       mov       rdi,7FB2E48023B8
       call      qword ptr [7FB2E6BAD908]
       mov       rbx,rax
       mov       rdi,[rbp-68]
       test      rdi,rdi
       jne       short M14_L166
       xor       r14d,r14d
       jmp       short M14_L167
M14_L166:
       call      qword ptr [7FB2E5EFD590]; System.Object.GetType()
       mov       r14,rax
M14_L167:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,rbx
       mov       rsi,r14
       mov       rdx,r15
       call      qword ptr [7FB2E5EFF750]
       mov       rsi,rax
       mov       rdi,r13
       call      qword ptr [7FB2E5EFF768]
       mov       rdi,r13
       call      CORINFO_HELP_THROW
       int       3
M14_L168:
       mov       rdi,offset MT_System.NotSupportedException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       call      qword ptr [7FB2E6BAD920]
       mov       rsi,rax
       mov       rdi,r13
       call      qword ptr [7FB2E5B1EF70]
       mov       rdi,r13
       call      CORINFO_HELP_THROW
       int       3
M14_L169:
       mov       rdi,7FB2E48023B8
       call      qword ptr [7FB2E6BAD908]
       mov       rbx,rax
       mov       rdi,[rbp-68]
       test      rdi,rdi
       jne       short M14_L170
       xor       r15d,r15d
       jmp       short M14_L171
M14_L170:
       call      qword ptr [7FB2E5EFD590]; System.Object.GetType()
       mov       r15,rax
M14_L171:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r14,rax
       mov       rdi,rbx
       mov       rsi,r15
       mov       rdx,r12
       call      qword ptr [7FB2E5EFF750]
       mov       rsi,rax
       mov       rdi,r14
       call      qword ptr [7FB2E5EFF768]
       mov       rdi,r14
       call      CORINFO_HELP_THROW
       int       3
M14_L172:
       mov       rdi,offset MT_System.NotSupportedException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [7FB2E6BAD920]
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7FB2E5B1EF70]
       mov       rdi,r15
       call      CORINFO_HELP_THROW
       int       3
M14_L173:
       lea       rdx,[rbp-58]
       mov       ecx,[rbp-104]
       mov       rdi,rbx
       mov       rsi,r14
       mov       r8d,[rbp-2C]
       call      qword ptr [7FB2E5EFD5F0]; System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(System.Object, System.Span`1<System.Object>, System.Reflection.BindingFlags)
       mov       r13,rax
       jmp       near ptr M14_L14
M14_L174:
       mov       rdi,[rdx]
       mov       rsi,rdi
       mov       edi,[rsi]
       and       edi,0F0000
       cmp       edi,50000
       jne       short M14_L177
       lea       rdi,[rdx+8]
       mov       rdx,rdi
       mov       [rbp-200],rdx
       cmp       byte ptr [rdx],0
       je        short M14_L175
       mov       [rbp-0C0],rsi
       mov       rdi,rsi
       call      00007FB3640850C0
       mov       rdi,rax
       mov       rsi,[rbp-0C0]
       mov       esi,[rsi+38]
       add       rsi,[rbp-200]
       call      qword ptr [7FB2E66A5BA8]; System.Runtime.CompilerServices.CastHelpers.Box(System.Runtime.CompilerServices.MethodTable*, Byte ByRef)
       mov       rdx,rax
       jmp       short M14_L176
M14_L175:
       xor       edx,edx
M14_L176:
       jmp       near ptr M14_L23
M14_L177:
       jmp       near ptr M14_L23
M14_L178:
       xor       edx,edx
       jmp       near ptr M14_L23
M14_L179:
       mov       rdi,offset MT_System.Reflection.MethodBaseInvoker
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-208],rax
       mov       rdi,rax
       mov       rsi,rbx
       call      qword ptr [7FB2E5EFD260]; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       lea       rdi,[rbx+48]
       mov       rsi,[rbp-208]
       call      CORINFO_HELP_ASSIGN_REF
M14_L180:
       mov       rdi,[rbx+48]
       mov       rsi,r14
       mov       edx,[rbp-2C]
       mov       rcx,r13
       mov       r8,r15
       mov       r9,r12
       cmp       [rdi],edi
       call      qword ptr [7FB2E6BAD080]
       mov       r13,rax
       jmp       near ptr M14_L15
M14_L181:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
       push      rax
       vzeroupper
       mov       rsi,rdi
       mov       rdi,offset MT_System.Exception
       call      System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       test      rax,rax
       jne       short M14_L182
       xor       eax,eax
       jmp       short M14_L183
M14_L182:
       mov       [rbp-1A0],rax
       test      dword ptr [rbp-2C],2000000
       sete      al
       movzx     eax,al
M14_L183:
       add       rsp,8
       ret
       push      rax
       vzeroupper
       mov       rdi,offset MT_System.Reflection.TargetInvocationException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdi,rbx
       mov       rsi,[rbp-1A0]
       call      qword ptr [7FB2E6BAD2D8]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 7062
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       push      rbp
       mov       rbp,rsp
       test      rsi,rsi
       je        short M15_L00
       cmp       [rsi],rdi
       jne       short M15_L01
M15_L00:
       mov       rax,rsi
       pop       rbp
       ret
M15_L01:
       pop       rbp
       jmp       qword ptr [7FB2E5EF4B28]; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
; Total bytes of code 26
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c.<GetResolved>b__8_0(System.Type)
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       xor       eax,eax
       mov       [rbp-18],rax
       mov       [rbp-8],rdi
       mov       [rbp-10],rsi
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-18],rax
       mov       rdi,[rbp-18]
       call      qword ptr [7FB2E66A7948]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache..ctor()
       mov       rax,[rbp-18]
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 63
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      r15
       push      rbx
       push      rax
       mov       rbx,rdi
       mov       r15,rdx
       test      rsi,rsi
       je        short M17_L00
       lea       rdi,[rbx+8]
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],r15
       add       rsp,8
       pop       rbx
       pop       r15
       ret
M17_L00:
       call      qword ptr [7FB2E6BAC528]
       int       3
; Total bytes of code 43
```
```assembly
; System.Runtime.CompilerServices.ConditionalWeakTable`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].GetOrAddLocked(System.__Canon, System.__Canon)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       rbx,rdi
       mov       r15,rsi
       mov       r14,rdx
       mov       rdi,[rbx+8]
       mov       [rbp-38],rdi
       xor       eax,eax
       mov       [rbp-24],eax
       test      rdi,rdi
       je        near ptr M18_L03
       call      qword ptr [7FB2E5773050]
       test      eax,eax
       jne       short M18_L00
       mov       rdi,[rbp-38]
       call      qword ptr [7FB2E5773060]
M18_L00:
       mov       dword ptr [rbp-24],1
       mov       rdi,[rbx+10]
       cmp       [rdi],dil
       lea       rdx,[rbp-30]
       mov       rsi,r15
       call      qword ptr [7FB2E577EB48]; Precode of System.Runtime.CompilerServices.ConditionalWeakTable`2+Container[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].FindEntry(System.__Canon, System.Object ByRef)
       mov       r13,[rbp-30]
       cmp       eax,0FFFFFFFF
       setne     dil
       movzx     edi,dil
       xor       eax,eax
       mov       [rbp-30],rax
       test      edi,edi
       jne       short M18_L02
       mov       r13,[rbx+10]
       mov       edi,[r13+28]
       mov       rax,[r13+18]
       cmp       edi,[rax+8]
       jl        short M18_L01
       mov       rdi,r13
       call      qword ptr [7FB2E577EB78]
       mov       r13,rax
       lea       rdi,[rbx+10]
       mov       rsi,r13
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
M18_L01:
       mov       rdi,r13
       mov       rsi,r15
       mov       rdx,r14
       cmp       [rdi],edi
       call      qword ptr [7FB2E577EB30]; Precode of System.Runtime.CompilerServices.ConditionalWeakTable`2+Container[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]].CreateEntryNoResize(System.__Canon, System.__Canon)
       jmp       short M18_L04
M18_L02:
       mov       r14,r13
       jmp       short M18_L04
M18_L03:
       xor       edi,edi
       call      qword ptr [7FB2E576DAD0]
       int       3
M18_L04:
       mov       rdi,[rbp-38]
       call      qword ptr [7FB2E57730A8]; Precode of System.Threading.Monitor.Exit(System.Object)
       mov       rax,r14
       add       rsp,20
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
       push      rax
       cmp       dword ptr [rbp-24],0
       je        short M18_L05
       mov       rdi,[rbp-38]
       call      qword ptr [7FB2E57730A8]; Precode of System.Threading.Monitor.Exit(System.Object)
M18_L05:
       nop
       add       rsp,8
       ret
; Total bytes of code 250
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rdi+20]
       mov       rax,[rax-18]
       mov       rcx,rax
       test      cl,1
       jne       short M19_L00
       ret
M19_L00:
       jmp       qword ptr [7FB2E5B15C20]; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
; Total bytes of code 23
```
```assembly
; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-90],rdi
       lea       rsi,[rbp-30]
       mov       [rbp-98],rsi
       lea       rdi,[rbp-88]
       call      qword ptr [7FB2E575D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-90]
       mov       rsi,[rbp-98]
       call      qword ptr [rax]
       lea       rdi,[rbp-88]
       call      qword ptr [7FB2E575D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-30]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 114
```
```assembly
; System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)
       push      rbp
       push      r15
       push      rbx
       sub       rsp,10
       lea       rbp,[rsp+20]
       mov       [rbp-18],rdi
       mov       rbx,rsi
       call      qword ptr [7FB2E5761B58]
       mov       r15,rax
       mov       rdi,rax
       call      qword ptr [7FB2E575D148]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,1
       call      qword ptr [7FB2E576C0B0]
       mov       rcx,rax
       test      rcx,rcx
       je        short M21_L00
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M21_L00
       mov       rsi,rax
       call      qword ptr [7FB2E575D180]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M21_L00:
       mov       rax,rcx
       add       rsp,10
       pop       rbx
       pop       r15
       pop       rbp
       ret
; Total bytes of code 95
```
```assembly
; System.String.Split(Char, System.StringSplitOptions)
       push      rax
       mov       [rsp+4],esi
       mov       r8d,edx
       lea       rsi,[rsp+4]
       mov       edx,1
       mov       ecx,7FFFFFFF
       call      qword ptr [7FB2E576D608]; Precode of System.String.SplitInternal(System.ReadOnlySpan`1<Char>, Int32, System.StringSplitOptions)
       nop
       add       rsp,8
       ret
; Total bytes of code 35
```
```assembly
; System.String.IsNullOrWhiteSpace(System.String)
       push      rbp
       mov       rbp,rsp
       test      rdi,rdi
       je        near ptr M23_L04
       mov       eax,[rdi+8]
       mov       ecx,0C
       inc       eax
M23_L00:
       dec       eax
       je        near ptr M23_L04
       movzx     edx,word ptr [rdi+rcx]
       cmp       edx,100
       jge       short M23_L02
       mov       edx,edx
       mov       rsi,7FB2E4D11DC8
       test      byte ptr [rsi+rdx],80
       jne       short M23_L03
M23_L01:
       xor       eax,eax
       pop       rbp
       ret
M23_L02:
       mov       esi,edx
       shr       esi,9
       mov       r8,7FB2E4D124B0
       movzx     esi,byte ptr [r8+rsi]
       shl       esi,6
       mov       r8d,edx
       shr       r8d,3
       and       r8d,3E
       add       esi,r8d
       mov       r8,7FB2E4D0FFE8
       movzx     esi,word ptr [r8+rsi]
       shl       esi,4
       and       edx,0F
       add       edx,esi
       mov       rsi,7FB2E4D18220
       movzx     edx,byte ptr [rsi+rdx]
       mov       rsi,7FB2E4D20BA0
       cmp       byte ptr [rsi+rdx],0
       jge       short M23_L01
M23_L03:
       add       rcx,2
       jmp       near ptr M23_L00
M23_L04:
       mov       eax,1
       pop       rbp
       ret
; Total bytes of code 171
```
```assembly
; System.MulticastDelegate.CtorOpened(System.Object, IntPtr, IntPtr)
       push      r15
       push      r14
       push      rbx
       mov       rbx,rdi
       mov       r15,rdx
       mov       r14,rcx
       lea       rdi,[rbx+8]
       mov       rsi,rbx
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],r14
       mov       [rbx+20],r15
       pop       rbx
       pop       r14
       pop       r15
       ret
; Total bytes of code 41
```
```assembly
; System.Linq.Enumerable.Any[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       mov       [rbp-30],rdi
       mov       r15,rdi
       mov       r14,rsi
       mov       rbx,rdx
       test      r14,r14
       je        near ptr M25_L08
       test      rbx,rbx
       je        near ptr M25_L09
       mov       rdi,r15
       call      qword ptr [7FB2E5D14D38]
       mov       r13,rax
       mov       r12,[r14]
       mov       rdi,r13
       call      qword ptr [7FB2E5D14CA8]
       cmp       r12,rax
       je        near ptr M25_L03
       mov       r12,[r14]
       mov       rdi,r13
       call      qword ptr [7FB2E5D148A0]
       cmp       r12,rax
       je        short M25_L02
       mov       rdi,r15
       call      qword ptr [7FB2E5D15558]
       mov       rdi,r14
       mov       r11,rax
       call      qword ptr [rax]
       mov       [rbp-40],rax
M25_L00:
       mov       rdi,rax
       lea       r11,[System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)]
       call      qword ptr [r11]
       test      eax,eax
       je        short M25_L01
       mov       rdi,r15
       call      qword ptr [7FB2E5D15560]
       mov       rdi,[rbp-40]
       mov       r11,rax
       call      qword ptr [rax]
       mov       rsi,rax
       mov       rdi,[rbx+8]
       call      qword ptr [rbx+18]
       test      eax,eax
       mov       rax,[rbp-40]
       je        short M25_L00
       mov       dword ptr [rbp-34],1
       call      M25_L10
       nop
       mov       eax,[rbp-34]
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M25_L01:
       mov       rdi,[rbp-40]
       lea       r11,[System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)]
       call      qword ptr [r11]
       jmp       short M25_L06
M25_L02:
       mov       rdi,r13
       call      qword ptr [7FB2E5D14F08]
       mov       rdi,rax
       mov       rsi,r14
       call      qword ptr [7FB2E5D15E40]; Precode of System.Runtime.InteropServices.CollectionsMarshal.AsSpan[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.List`1<System.__Canon>)
       mov       r14,rax
       mov       r15d,edx
       mov       rdi,r13
       call      qword ptr [7FB2E5D14898]
       mov       rdi,rax
       mov       rsi,r14
       mov       edx,r15d
       call      qword ptr [7FB2E5D15C20]; Precode of System.Span`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.Span`1<System.__Canon>)
       mov       r15,rax
       jmp       short M25_L04
M25_L03:
       mov       rdi,r13
       call      qword ptr [7FB2E5D14890]
       mov       rdi,rax
       mov       rsi,r14
       call      qword ptr [7FB2E5D15BC8]; Precode of System.ReadOnlySpan`1[[System.__Canon, System.Private.CoreLib]].op_Implicit(System.__Canon[])
       mov       r15,rax
M25_L04:
       mov       r14d,edx
       test      r14d,r14d
       jle       short M25_L06
       xor       r13d,r13d
M25_L05:
       mov       rsi,[r15+r13]
       mov       rdi,[rbx+8]
       call      qword ptr [rbx+18]
       test      eax,eax
       jne       short M25_L07
       add       r13,8
       dec       r14d
       jne       short M25_L05
M25_L06:
       xor       eax,eax
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M25_L07:
       mov       eax,1
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M25_L08:
       mov       edi,11
       call      qword ptr [7FB2E5D16150]
       int       3
M25_L09:
       mov       edi,0C
       call      qword ptr [7FB2E5D16150]
       int       3
M25_L10:
       push      rax
       mov       rax,[rbp-40]
       test      rax,rax
       je        short M25_L11
       mov       rdi,rax
       lea       r11,[System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)]
       call      qword ptr [r11]
M25_L11:
       nop
       add       rsp,8
       ret
; Total bytes of code 426
```
```assembly
; System.String.Concat(System.String, System.String, System.String)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       push      rax
       lea       rbp,[rsp+30]
       mov       r15,rdi
       mov       r14,rsi
       mov       rbx,rdx
       test      r15,r15
       je        near ptr M26_L02
       mov       r13d,[r15+8]
       test      r13d,r13d
       je        near ptr M26_L02
       test      r14,r14
       je        near ptr M26_L01
       mov       r12d,[r14+8]
       test      r12d,r12d
       je        near ptr M26_L01
       test      rbx,rbx
       je        short M26_L00
       cmp       dword ptr [rbx+8],0
       je        short M26_L00
       mov       edi,r13d
       mov       eax,r12d
       add       rdi,rax
       mov       eax,[rbx+8]
       add       rdi,rax
       cmp       rdi,7FFFFFFF
       jg        near ptr M26_L03
       movsxd    rdi,edi
       call      qword ptr [7FB2E576D318]; Precode of System.String.FastAllocateString(IntPtr)
       mov       [rbp-30],rax
       mov       rdi,rax
       mov       rdx,r15
       xor       esi,esi
       call      qword ptr [7FB2E576D488]; Precode of System.String.CopyStringContent(System.String, Int32, System.String)
       mov       esi,r13d
       mov       rdi,[rbp-30]
       mov       rdx,r14
       call      qword ptr [7FB2E576D488]; Precode of System.String.CopyStringContent(System.String, Int32, System.String)
       lea       esi,[r12+r13]
       mov       rdi,[rbp-30]
       mov       rdx,rbx
       call      qword ptr [7FB2E576D488]; Precode of System.String.CopyStringContent(System.String, Int32, System.String)
       mov       rax,[rbp-30]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M26_L00:
       mov       rsi,r14
       mov       rdi,r15
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M26_L01:
       mov       rsi,rbx
       mov       rdi,r15
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M26_L02:
       mov       rsi,rbx
       mov       rdi,r14
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M26_L03:
       call      qword ptr [7FB2E5770B00]
       int       3
; Total bytes of code 284
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       push      rbx
       sub       rsp,10
       mov       [rsp+8],rdi
       mov       rbx,rdi
       mov       rdi,[rbx]
       call      qword ptr [7FB2E575FD68]
       mov       rdi,rax
       call      qword ptr [7FB2E575D190]; Precode of System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rsi,[rax]
       lea       rdi,[rbx+8]
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,10
       pop       rbx
       ret
; Total bytes of code 51
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver.ResolveProperty(System.Type, System.String, System.String)
       push      rbp
       sub       rsp,240
       lea       rbp,[rsp+240]
       xor       eax,eax
       mov       [rbp-238],rax
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-230],xmm8
       mov       rax,0FFFFFFFFFFFFFE20
M28_L00:
       vmovdqa   xmmword ptr [rbp+rax-40],xmm8
       vmovdqa   xmmword ptr [rbp+rax-30],xmm8
       vmovdqa   xmmword ptr [rbp+rax-20],xmm8
       add       rax,30
       jne       short M28_L00
       mov       [rbp-30],rdi
       mov       [rbp-38],rsi
       mov       [rbp-40],rdx
       mov       dword ptr [rbp-1B8],3E8
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_0
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0F8],rax
       mov       rdi,[rbp-0F8]
       call      qword ptr [7FB2E66A7F30]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_0..ctor()
       mov       rax,[rbp-0F8]
       mov       [rbp-48],rax
       mov       rax,[rbp-48]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-38]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-30]
       cmp       [rdi],edi
       call      qword ptr [7FB2E6496D90]; System.Type.get_IsInterface()
       test      eax,eax
       je        near ptr M28_L01
       mov       rdi,offset MT_System.Type[]
       mov       esi,1
       call      CORINFO_HELP_NEWARR_1_PTR
       mov       [rbp-180],rax
       mov       rdi,[rbp-180]
       mov       rdx,[rbp-30]
       xor       esi,esi
       call      qword ptr [7FB2E5B157A0]; System.Runtime.CompilerServices.CastHelpers.StelemRef(System.Object[], IntPtr, System.Object)
       mov       rax,[rbp-30]
       mov       [rbp-188],rax
       mov       rdi,[rbp-188]
       mov       rsi,7FB2E66DA0C8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-188]
       mov       rax,[rbp-188]
       mov       rax,[rax]
       mov       rax,[rax+98]
       call      qword ptr [rax+38]
       mov       [rbp-1C0],rax
       mov       rdx,[rbp-1C0]
       mov       rsi,[rbp-180]
       mov       rdi,7FB2E66D9F28
       call      qword ptr [7FB2E649EA00]; System.Linq.Enumerable.Concat[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-1C8],rax
       mov       rsi,[rbp-1C8]
       mov       rdi,7FB2E66D9FB0
       call      qword ptr [7FB2E649EA30]; System.Linq.Enumerable.Distinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-50],rax
       jmp       near ptr M28_L05
M28_L01:
       mov       rdi,offset MT_System.Collections.Generic.List<System.Type>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-100],rax
       mov       rdi,[rbp-100]
       call      qword ptr [7FB2E649E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-100]
       mov       [rbp-68],rax
       mov       rax,[rbp-30]
       mov       [rbp-70],rax
       jmp       short M28_L03
M28_L02:
       mov       rdi,7FB2E66DA1D0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,[rbp-68]
       mov       rsi,[rbp-70]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5C069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
       mov       rax,[rbp-70]
       mov       [rbp-190],rax
       mov       rdi,[rbp-190]
       mov       rsi,7FB2E66DA1D8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-190]
       mov       rax,[rbp-190]
       mov       rax,[rax]
       mov       rax,[rax+98]
       call      qword ptr [rax+20]
       mov       [rbp-70],rax
M28_L03:
       mov       eax,[rbp-1B8]
       dec       eax
       mov       [rbp-1B8],eax
       cmp       dword ptr [rbp-1B8],0
       jg        short M28_L04
       lea       rdi,[rbp-1B8]
       mov       esi,50
       call      CORINFO_HELP_PATCHPOINT
M28_L04:
       cmp       qword ptr [rbp-70],0
       jne       near ptr M28_L02
       mov       rdi,7FB2E66DA2E0
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-68]
       mov       [rbp-50],rax
M28_L05:
       mov       rax,7F93850009E0
       mov       rax,[rax]
       mov       [rbp-108],rax
       mov       rax,[rbp-50]
       mov       [rbp-110],rax
       mov       rax,[rbp-108]
       mov       [rbp-118],rax
       cmp       qword ptr [rbp-108],0
       jne       short M28_L06
       mov       rdi,7FB2E66DA2E4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,offset MT_System.Func<System.Type, System.Collections.Generic.IEnumerable<System.Reflection.PropertyInfo>>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-178],rax
       mov       rax,7F93850009D0
       mov       rsi,[rax]
       mov       rdi,[rbp-178]
       mov       rdx,offset Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c.<ResolveProperty>b__12_0(System.Type)
       call      qword ptr [7FB2E5B16E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rsi,[rbp-178]
       mov       rdi,7F93850009E0
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-178]
       mov       [rbp-118],rax
M28_L06:
       mov       rdi,offset MT_System.Func<System.Reflection.PropertyInfo, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-120],rax
       mov       rdx,[rbp-118]
       mov       rsi,[rbp-110]
       mov       rdi,7FB2E66D9D08
       call      qword ptr [7FB2E66A7E40]; System.Linq.Enumerable.SelectMany[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,System.Collections.Generic.IEnumerable`1<System.__Canon>>)
       mov       [rbp-128],rax
       mov       rdi,[rbp-120]
       mov       rsi,[rbp-48]
       mov       rdx,offset Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_0.<ResolveProperty>b__1(System.Reflection.PropertyInfo)
       call      qword ptr [7FB2E5B16E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,offset MT_System.Collections.Generic.List<System.Reflection.PropertyInfo>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-130],rax
       mov       rdx,[rbp-120]
       mov       rsi,[rbp-128]
       mov       rdi,7FB2E66064E0
       call      qword ptr [7FB2E649CCA8]; System.Linq.Enumerable.Where[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       mov       [rbp-1D0],rax
       mov       rsi,[rbp-1D0]
       mov       rdi,7FB2E66D9D90
       call      qword ptr [7FB2E649EA30]; System.Linq.Enumerable.Distinct[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-1D8],rax
       mov       rsi,[rbp-1D8]
       mov       rdi,7FB2E66D9E18
       call      qword ptr [7FB2E649EAC0]; System.Linq.Enumerable.ToArray[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>)
       mov       [rbp-138],rax
       mov       rdi,[rbp-130]
       call      qword ptr [7FB2E649E850]; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-130]
       mov       [rbp-58],rax
       mov       rax,[rbp-138]
       mov       [rbp-78],rax
       xor       eax,eax
       mov       [rbp-7C],eax
       jmp       near ptr M28_L12
M28_L07:
       mov       rax,[rbp-78]
       mov       ecx,[rbp-7C]
       cmp       ecx,[rax+8]
       jae       near ptr M28_L19
       mov       edx,ecx
       lea       rax,[rax+rdx*8+10]
       mov       rax,[rax]
       mov       [rbp-88],rax
       mov       rdi,offset MT_Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_1
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-140],rax
       mov       rdi,[rbp-140]
       call      qword ptr [7FB2E66A7F78]; Digitemal.DynamicComparer.Internal.PropertyPathResolver+<>c__DisplayClass12_1..ctor()
       mov       rax,[rbp-140]
       mov       [rbp-90],rax
       mov       rax,[rbp-88]
       mov       [rbp-198],rax
       mov       rdi,[rbp-198]
       mov       rsi,7FB2E66DA2E8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-198]
       mov       rax,[rbp-198]
       mov       rax,[rax]
       mov       rax,[rax+58]
       call      qword ptr [rax]
       mov       [rbp-98],rax
       mov       rax,[rbp-90]
       mov       [rbp-148],rax
       cmp       qword ptr [rbp-98],0
       je        short M28_L08
       mov       rdi,[rbp-98]
       cmp       [rdi],edi
       call      qword ptr [7FB2E66A7F90]; System.Reflection.MethodBase.get_IsVirtual()
       test      eax,eax
       jne       short M28_L09
       mov       rdi,7FB2E66DA3F0
       call      CORINFO_HELP_COUNTPROFILE32
M28_L08:
       mov       rax,[rbp-148]
       mov       [rbp-150],rax
       mov       rax,[rbp-98]
       mov       [rbp-158],rax
       jmp       short M28_L10
M28_L09:
       mov       rdi,7FB2E66DA3F4
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-148]
       mov       [rbp-150],rax
       mov       rax,[rbp-98]
       mov       [rbp-1A0],rax
       mov       rdi,[rbp-1A0]
       mov       rsi,7FB2E66DA3F8
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-1A0]
       mov       rax,[rbp-1A0]
       mov       rax,[rax]
       mov       rax,[rax+68]
       call      qword ptr [rax]
       mov       [rbp-158],rax
M28_L10:
       mov       rax,[rbp-150]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-158]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Func<System.Reflection.PropertyInfo, System.Boolean>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-160],rax
       mov       rdi,[rbp-160]
       mov       rsi,[rbp-90]
       mov       rdx,7FB2E66A3F18
       call      qword ptr [7FB2E5B16E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdx,[rbp-160]
       mov       rsi,[rbp-58]
       mov       rdi,7FB2E66D9EA0
       call      qword ptr [7FB2E66A7AC8]; System.Linq.Enumerable.Any[[System.__Canon, System.Private.CoreLib]](System.Collections.Generic.IEnumerable`1<System.__Canon>, System.Func`2<System.__Canon,Boolean>)
       test      eax,eax
       jne       short M28_L11
       mov       rdi,7FB2E66DA500
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rdi,[rbp-58]
       mov       rsi,[rbp-88]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5C069D8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].Add(System.__Canon)
M28_L11:
       mov       rdi,7FB2E66DA504
       call      CORINFO_HELP_COUNTPROFILE32
       mov       eax,[rbp-7C]
       inc       eax
       mov       [rbp-7C],eax
M28_L12:
       mov       eax,[rbp-1B8]
       dec       eax
       mov       [rbp-1B8],eax
       cmp       dword ptr [rbp-1B8],0
       jg        short M28_L13
       lea       rdi,[rbp-1B8]
       mov       esi,0FD
       call      CORINFO_HELP_PATCHPOINT
M28_L13:
       mov       rax,[rbp-78]
       mov       eax,[rax+8]
       cmp       eax,[rbp-7C]
       jg        near ptr M28_L07
       mov       rdi,[rbp-58]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5C06988]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Count()
       cmp       eax,1
       je        near ptr M28_L14
       lea       rdi,[rbp-0C0]
       mov       esi,48
       mov       edx,3
       call      qword ptr [7FB2E5B17990]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       mov       edi,28F
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-1E0],rax
       mov       rsi,[rbp-1E0]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0C0]
       mov       rsi,[rbp-40]
       call      qword ptr [7FB2E5EFE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,4A5
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-1E8],rax
       mov       rsi,[rbp-1E8]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rax,[rbp-48]
       mov       rsi,[rax+8]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7FB2E5EFE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,509
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-1F0],rax
       mov       rsi,[rbp-1F0]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0C0]
       mov       rdx,[rbp-30]
       mov       rsi,7FB2E66D1018
       call      qword ptr [7FB2E5EFE8F8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       mov       edi,289
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-1F8],rax
       mov       rsi,[rbp-1F8]
       lea       rdi,[rbp-0C0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-170],rax
       lea       rdi,[rbp-0C0]
       call      qword ptr [7FB2E5B179C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       [rbp-200],rax
       mov       edi,32B
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-208],rax
       mov       rsi,[rbp-200]
       mov       rdx,[rbp-208]
       mov       rdi,[rbp-170]
       call      qword ptr [7FB2E649E190]
       mov       rdi,[rbp-170]
       call      CORINFO_HELP_THROW
       int       3
M28_L14:
       mov       rdi,[rbp-58]
       xor       esi,esi
       cmp       [rdi],edi
       call      qword ptr [7FB2E5C069B8]; Precode of System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].get_Item(Int32)
       mov       [rbp-60],rax
       mov       rax,[rbp-60]
       mov       [rbp-1A8],rax
       mov       rdi,[rbp-1A8]
       mov       rsi,7FB2E66DA508
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-1A8]
       mov       rax,[rbp-1A8]
       mov       rax,[rax]
       mov       rax,[rax+50]
       call      qword ptr [rax+18]
       cmp       dword ptr [rax+8],0
       jne       near ptr M28_L15
       mov       rax,[rbp-60]
       mov       [rbp-1B0],rax
       mov       rdi,[rbp-1B0]
       mov       rsi,7FB2E66DA610
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rdi,[rbp-1B0]
       mov       rax,[rbp-1B0]
       mov       rax,[rax]
       mov       rax,[rax+58]
       call      qword ptr [rax]
       mov       [rbp-0C8],rax
       cmp       qword ptr [rbp-0C8],0
       je        near ptr M28_L17
       mov       rdi,[rbp-0C8]
       cmp       [rdi],edi
       call      qword ptr [7FB2E66AC000]; System.Reflection.MethodBase.get_IsPublic()
       test      eax,eax
       je        near ptr M28_L16
       mov       rdi,[rbp-0C8]
       cmp       [rdi],edi
       call      qword ptr [7FB2E66AC018]; System.Reflection.MethodBase.get_IsStatic()
       test      eax,eax
       je        near ptr M28_L18
       mov       rdi,7FB2E66DA718
       call      CORINFO_HELP_COUNTPROFILE32
M28_L15:
       lea       rdi,[rbp-0F0]
       mov       esi,47
       mov       edx,3
       call      qword ptr [7FB2E5B17990]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler..ctor(Int32, Int32)
       mov       edi,28F
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-210],rax
       mov       rsi,[rbp-210]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0F0]
       mov       rsi,[rbp-40]
       call      qword ptr [7FB2E5EFE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,517
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-218],rax
       mov       rsi,[rbp-218]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rax,[rbp-48]
       mov       rsi,[rax+8]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7FB2E5EFE9D0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted(System.String)
       mov       edi,509
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-220],rax
       mov       rsi,[rbp-220]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       lea       rdi,[rbp-0F0]
       mov       rdx,[rbp-30]
       mov       rsi,7FB2E66D1018
       call      qword ptr [7FB2E5EFE8F8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendFormatted[[System.__Canon, System.Private.CoreLib]](System.__Canon)
       mov       edi,289
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-228],rax
       mov       rsi,[rbp-228]
       lea       rdi,[rbp-0F0]
       call      qword ptr [7FB2E5B179A8]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.AppendLiteral(System.String)
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-168],rax
       lea       rdi,[rbp-0F0]
       call      qword ptr [7FB2E5B179C0]; System.Runtime.CompilerServices.DefaultInterpolatedStringHandler.ToStringAndClear()
       mov       [rbp-230],rax
       mov       edi,32B
       mov       rsi,7FB2E66CE730
       call      qword ptr [7FB2E5B1EF40]
       mov       [rbp-238],rax
       mov       rsi,[rbp-230]
       mov       rdx,[rbp-238]
       mov       rdi,[rbp-168]
       call      qword ptr [7FB2E649E190]
       mov       rdi,[rbp-168]
       call      CORINFO_HELP_THROW
       int       3
M28_L16:
       mov       rdi,7FB2E66DA71C
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M28_L15
M28_L17:
       mov       rdi,7FB2E66DA720
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M28_L15
M28_L18:
       mov       rdi,7FB2E66DA724
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-60]
       add       rsp,240
       pop       rbp
       ret
M28_L19:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 2646
```
```assembly
; System.Linq.Expressions.Expression.Parameter(System.Type, System.String)
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       mov       rdi,rbx
       mov       esi,1
       call      qword ptr [7FB2E69AFA50]; Precode of System.Linq.Expressions.Expression.Validate(System.Type, Boolean)
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       mov       r14d,eax
       test      r14d,r14d
       je        short M29_L00
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       call      qword ptr [r11]
       mov       rbx,rax
M29_L00:
       mov       edx,r14d
       mov       rdi,rbx
       mov       rsi,r15
       lea       rax,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
; Total bytes of code 100
```
```assembly
; System.Linq.Expressions.Expression.Convert(System.Linq.Expressions.Expression, System.Type)
       lea       rax,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       xor       edx,edx
       jmp       qword ptr [rax]
; Total bytes of code 12
```
```assembly
; System.Linq.Expressions.Expression.Property(System.Linq.Expressions.Expression, System.Reflection.PropertyInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       r15,rdi
       mov       rbx,rsi
       mov       rsi,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       r14,[rsi]
       mov       rsi,r14
       mov       rdi,rbx
       call      qword ptr [7FB2E69ADA98]; Precode of System.ArgumentNullException.ThrowIfNull(System.Object, System.String)
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       esi,1
       cmp       [rdi],edi
       call      qword ptr [r11]
       mov       r13,rax
       mov       rdi,r13
       xor       esi,esi
       call      qword ptr [7FB2E69ADC50]; Precode of System.Reflection.MethodInfo.op_Equality(System.Reflection.MethodInfo, System.Reflection.MethodInfo)
       test      eax,eax
       jne       short M31_L00
       mov       rdi,r13
       call      qword ptr [7FB2E69B1AE8]; Precode of System.Dynamic.Utils.TypeExtensions.GetParametersCached(System.Reflection.MethodBase)
       cmp       dword ptr [rax+8],0
       je        short M31_L01
       jmp       near ptr M31_L05
M31_L00:
       mov       rdi,rbx
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       esi,1
       call      qword ptr [r11]
       mov       r13,rax
       mov       rdi,r13
       xor       esi,esi
       call      qword ptr [7FB2E69ADC50]; Precode of System.Reflection.MethodInfo.op_Equality(System.Reflection.MethodInfo, System.Reflection.MethodInfo)
       test      eax,eax
       jne       near ptr M31_L04
       mov       rdi,r13
       call      qword ptr [7FB2E69B1AE8]; Precode of System.Dynamic.Utils.TypeExtensions.GetParametersCached(System.Reflection.MethodBase)
       cmp       dword ptr [rax+8],1
       jne       near ptr M31_L05
M31_L01:
       mov       rdi,r13
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       test      eax,eax
       jne       short M31_L02
       test      r15,r15
       je        near ptr M31_L07
       mov       rsi,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       rsi,[rsi]
       mov       rdi,r15
       mov       edx,0FFFFFFFF
       call      qword ptr [7FB2E69B1A98]; Precode of System.Dynamic.Utils.ExpressionUtils.RequiresCanRead(System.Linq.Expressions.Expression, System.String, Int32)
       mov       rdi,r15
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       call      qword ptr [r11]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E69B1B68]; Precode of System.Dynamic.Utils.TypeUtils.IsValidInstanceType(System.Reflection.MemberInfo, System.Type)
       test      eax,eax
       jne       short M31_L03
       jmp       near ptr M31_L08
M31_L02:
       test      r15,r15
       jne       short M31_L06
M31_L03:
       mov       rsi,r14
       mov       rdi,r13
       call      qword ptr [7FB2E69AF2D0]; Precode of System.Linq.Expressions.Expression.ValidateMethodInfo(System.Reflection.MethodInfo, System.String)
       call      qword ptr [7FB2E69A2DD8]
       mov       r14,rax
       lea       rdi,[r14+8]
       mov       rsi,r15
       call      qword ptr [7FB2E699FD68]; CORINFO_HELP_ASSIGN_REF
       lea       rdi,[r14+10]
       mov       rsi,rbx
       call      qword ptr [7FB2E699FD68]; CORINFO_HELP_ASSIGN_REF
       mov       rax,r14
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M31_L04:
       mov       rsi,r14
       mov       rdi,rbx
       call      qword ptr [7FB2E69B0018]
       mov       rdi,rax
       call      qword ptr [7FB2E699FD40]; CORINFO_HELP_THROW
       int       3
M31_L05:
       mov       rsi,r14
       mov       rdi,r13
       call      qword ptr [7FB2E69B01E8]
       mov       rdi,rax
       call      qword ptr [7FB2E699FD40]; CORINFO_HELP_THROW
       int       3
M31_L06:
       mov       rdi,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       mov       rdi,[rdi]
       call      qword ptr [7FB2E69AFE00]
       mov       rdi,rax
       call      qword ptr [7FB2E699FD40]; CORINFO_HELP_THROW
       int       3
M31_L07:
       mov       rdi,r14
       call      qword ptr [7FB2E69AFE00]
       mov       rdi,rax
       call      qword ptr [7FB2E699FD40]; CORINFO_HELP_THROW
       int       3
M31_L08:
       mov       rdi,r15
       lea       r11,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       call      qword ptr [r11]
       mov       rsi,rax
       mov       rdx,r14
       mov       rdi,rbx
       call      qword ptr [7FB2E69B0040]
       mov       rdi,rax
       call      qword ptr [7FB2E699FD40]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 435
```
```assembly
; System.Linq.Expressions.Expression.Lambda[[System.__Canon, System.Private.CoreLib]](System.Linq.Expressions.Expression, System.Linq.Expressions.ParameterExpression[])
       push      r15
       push      rbx
       push      rax
       mov       [rsp],rdi
       mov       rbx,rsi
       mov       r15,rdx
       call      qword ptr [7FB2E69A2470]
       mov       rdi,rax
       call      qword ptr [7FB2E69A2488]
       mov       rdi,rax
       mov       r8,r15
       mov       rsi,rbx
       lea       rax,[System.Dynamic.Utils.Helpers.IncrementCount[[System.__Canon, System.Private.CoreLib]](System.__Canon, System.Collections.Generic.Dictionary`2<System.__Canon,Int32>)]
       xor       edx,edx
       xor       ecx,ecx
       add       rsp,8
       pop       rbx
       pop       r15
       jmp       qword ptr [rax]
; Total bytes of code 59
```
```assembly
; System.Linq.Expressions.Expression`1[[System.__Canon, System.Private.CoreLib]].Compile()
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       [rbp-20],rdi
       mov       rbx,rdi
       call      qword ptr [7FB2E69ADC00]; Precode of System.Runtime.CompilerServices.RuntimeFeature.get_IsDynamicCodeSupported()
       test      eax,eax
       jne       short M33_L01
       call      qword ptr [7FB2E69A34D0]
       mov       r15,rax
       mov       rdi,r15
       call      qword ptr [7FB2E69B08A8]
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [7FB2E69B08B0]
       mov       r15,rax
       cmp       [r15],r15b
       mov       rdi,[rbx]
       call      qword ptr [7FB2E69A12C8]
       mov       r14,rax
       mov       rdi,r15
       xor       esi,esi
       call      qword ptr [7FB2E69B0BD8]
       mov       rcx,rax
       test      rcx,rcx
       je        short M33_L00
       mov       rdi,r14
       cmp       [rcx],rdi
       je        short M33_L00
       mov       rsi,rax
       call      qword ptr [7FB2E699FDB0]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M33_L00:
       mov       rax,rcx
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
M33_L01:
       mov       rdi,[rbx]
       call      qword ptr [7FB2E69A12C8]
       mov       r15,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E69B1220]; Precode of System.Linq.Expressions.Compiler.LambdaCompiler.Compile(System.Linq.Expressions.LambdaExpression)
       mov       rcx,rax
       test      rcx,rcx
       je        short M33_L02
       mov       rdi,r15
       cmp       [rcx],rdi
       je        short M33_L02
       mov       rsi,rax
       call      qword ptr [7FB2E699FDB0]; Precode of System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       rcx,rax
M33_L02:
       mov       rax,rcx
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 193
```
```assembly
; System.Nullable.GetUnderlyingType(System.Type)
       push      rbp
       push      r15
       push      rbx
       lea       rbp,[rsp+10]
       mov       rbx,rdi
       test      rbx,rbx
       je        short M34_L04
       mov       rdi,offset MT_System.RuntimeType
       cmp       [rbx],rdi
       jne       short M34_L06
       mov       rdi,[rbx+18]
       test      dil,2
       jne       short M34_L05
       mov       edi,[rdi]
       test      edi,80000000
       je        short M34_L00
       xor       eax,eax
       jmp       short M34_L01
M34_L00:
       test      dil,30
       setne     al
       movzx     eax,al
M34_L01:
       movzx     r15d,al
M34_L02:
       test      r15d,r15d
       jne       short M34_L07
M34_L03:
       xor       eax,eax
       pop       rbx
       pop       r15
       pop       rbp
       ret
M34_L04:
       mov       edi,1E1F
       mov       rsi,7FB2E4C44000
       call      qword ptr [7FB2E5B1EF40]
       mov       rdi,rax
       call      qword ptr [7FB2E6BAC2A0]
       int       3
M34_L05:
       xor       eax,eax
       jmp       short M34_L01
M34_L06:
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+60]
       call      qword ptr [rax+8]
       mov       r15d,eax
       jmp       short M34_L02
M34_L07:
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+60]
       call      qword ptr [rax+10]
       test      eax,eax
       jne       short M34_L03
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+68]
       call      qword ptr [rax+18]
       mov       rdi,7FB2E480A158
       cmp       rax,rdi
       jne       short M34_L03
       mov       rdi,rbx
       mov       rax,[rbx]
       mov       rax,[rax+68]
       call      qword ptr [rax+28]
       cmp       dword ptr [rax+8],0
       jbe       short M34_L08
       mov       rax,[rax+10]
       pop       rbx
       pop       r15
       pop       rbp
       ret
M34_L08:
       call      CORINFO_HELP_RNGCHKFAIL
       int       3
; Total bytes of code 214
```
```assembly
; System.Collections.Generic.List`1[[System.__Canon, System.Private.CoreLib]].ToArray()
       push      r15
       push      r14
       push      rbx
       sub       rsp,10
       mov       [rsp+8],rdi
       mov       rbx,rdi
       mov       r15d,[rbx+10]
       test      r15d,r15d
       je        short M35_L00
       mov       rdi,[rbx]
       call      qword ptr [7FB2E5760600]
       mov       rdi,rax
       movsxd    rsi,r15d
       call      qword ptr [7FB2E575D178]; CORINFO_HELP_NEWARR_1_DIRECT
       mov       r14,rax
       mov       rdi,[rbx+8]
       mov       edx,r15d
       mov       rsi,r14
       call      qword ptr [7FB2E576BDD0]; Precode of System.Array.Copy(System.Array, System.Array, Int32)
       mov       rax,r14
       add       rsp,10
       pop       rbx
       pop       r14
       pop       r15
       ret
M35_L00:
       mov       rdi,[rbx]
       call      qword ptr [7FB2E575FDB0]
       mov       rdi,rax
       call      qword ptr [7FB2E575D190]; Precode of System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBase(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rax]
       add       rsp,10
       pop       rbx
       pop       r14
       pop       r15
       ret
; Total bytes of code 110
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath..ctor(System.Func`2<System.Object,System.Object>[], System.Type, System.Reflection.PropertyInfo[])
       push      rbp
       sub       rsp,30
       lea       rbp,[rsp+30]
       xor       eax,eax
       mov       [rbp-28],rax
       mov       [rbp-8],rdi
       mov       [rbp-10],rsi
       mov       [rbp-18],rdx
       mov       [rbp-20],rcx
       mov       rdi,offset MT_System.Collections.Generic.Dictionary<System.Type, System.Delegate>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-28],rax
       mov       rdi,[rbp-28]
       call      qword ptr [7FB2E649D7D0]; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor()
       mov       rax,[rbp-8]
       lea       rdi,[rax+20]
       mov       rsi,[rbp-28]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-8]
       call      qword ptr [7FB2E5B1C270]; System.Object..ctor()
       mov       rax,[rbp-8]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-8]
       lea       rdi,[rax+10]
       mov       rsi,[rbp-18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,[rbp-8]
       lea       rdi,[rax+18]
       mov       rsi,[rbp-20]
       call      CORINFO_HELP_ASSIGN_REF
       nop
       add       rsp,30
       pop       rbp
       ret
; Total bytes of code 146
```
```assembly
; System.RuntimeTypeHandle.<GetModule>g__GetModuleWorker|46_0(System.RuntimeType)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp-30],rdi
       lea       rdi,[rbp-30]
       mov       [rbp-98],rdi
       lea       rsi,[rbp-38]
       mov       [rbp-0A0],rsi
       lea       rdi,[rbp-90]
       call      qword ptr [7FB2E575D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-98]
       mov       rsi,[rbp-0A0]
       call      qword ptr [rax]
       lea       rdi,[rbp-90]
       call      qword ptr [7FB2E575D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-38]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 122
```
```assembly
; System.ModuleHandle.GetModuleType(System.Reflection.RuntimeModule)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,48
       vzeroupper
       lea       rbp,[rsp+70]
       xor       eax,eax
       mov       [rbp-38],rax
       mov       [rbp-30],rdi
       lea       rdi,[rbp-70]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       rbx,rax
       mov       rdi,rsp
       mov       [rbp-58],rdi
       mov       rdi,rbp
       mov       [rbp-48],rdi
       mov       rdi,[rbp-30]
       mov       rsi,[rdi+18]
       lea       rdi,[rbp-30]
       lea       rdx,[rbp-38]
       mov       rax,7FB2E5F66D68
       mov       [rbp-60],rax
       lea       rax,[M38_L00]
       mov       [rbp-50],rax
       lea       rax,[rbp-70]
       mov       [rbx+8],rax
       mov       byte ptr [rbx+4],0
       mov       rax,7FB364117A60
       call      rax
M38_L00:
       mov       byte ptr [rbx+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M38_L01
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M38_L01:
       mov       rax,[rbp-68]
       mov       [rbx+8],rax
       mov       rax,[rbp-38]
       add       rsp,48
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 169
```
```assembly
; System.String.GetNonRandomizedHashCode()
       push      rbp
       sub       rsp,10
       lea       rbp,[rsp+10]
       xor       eax,eax
       mov       [rbp-8],rax
       cmp       [rdi],dil
       lea       rax,[rdi+0C]
       mov       [rbp-8],rax
       mov       eax,15051505
       mov       ecx,15051505
       mov       rdx,[rbp-8]
       mov       edi,[rdi+8]
       cmp       edi,2
       jle       short M39_L01
       nop       dword ptr [rax]
       nop       dword ptr [rax+rax]
M39_L00:
       add       edi,0FFFFFFFC
       mov       esi,eax
       rol       esi,5
       add       eax,esi
       xor       eax,[rdx]
       mov       esi,ecx
       rol       esi,5
       add       ecx,esi
       xor       ecx,[rdx+4]
       add       rdx,8
       cmp       edi,2
       jg        short M39_L00
M39_L01:
       test      edi,edi
       jle       short M39_L02
       mov       edi,ecx
       rol       edi,5
       add       edi,ecx
       mov       ecx,edi
       xor       ecx,[rdx]
M39_L02:
       imul      ecx,5D588B65
       add       eax,ecx
       add       rsp,10
       pop       rbp
       ret
; Total bytes of code 124
```
```assembly
; System.HashCode.Combine[[System.Int32, System.Private.CoreLib],[System.Int32, System.Private.CoreLib]](Int32, Int32)
       push      rbp
       mov       rbp,rsp
       imul      eax,edi,0C2B2AE3D
       add       eax,5F0F0EF
       rol       eax,11
       imul      eax,27D4EB2F
       imul      ecx,esi,0C2B2AE3D
       add       eax,ecx
       rol       eax,11
       imul      eax,27D4EB2F
       mov       ecx,eax
       shr       ecx,0F
       xor       ecx,eax
       imul      eax,ecx,85EBCA77
       mov       ecx,eax
       shr       ecx,0D
       xor       ecx,eax
       imul      eax,ecx,0C2B2AE3D
       mov       ecx,eax
       shr       ecx,10
       xor       eax,ecx
       pop       rbp
       ret
; Total bytes of code 76
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.StelemRef_Helper(System.Object ByRef, Void*, System.Object)
       push      rbp
       push      rbx
       push      rax
       lea       rbp,[rsp+10]
       mov       rax,7F9385000038
       mov       rax,[rax]
       mov       rcx,[rdx]
       add       rax,10
       rorx      r8,rcx,20
       xor       r8,rsi
       mov       r9,9E3779B97F4A7C15
       imul      r8,r9
       mov       r9d,[rax]
       shrx      r8,r8,r9
       xor       r9d,r9d
       xchg      ax,ax
M41_L00:
       lea       r10d,[r8+1]
       movsxd    r10,r10d
       lea       r10,[r10+r10*2]
       lea       r10,[rax+r10*8]
       mov       r11d,[r10]
       and       r11d,0FFFFFFFE
       cmp       [r10+8],rcx
       jne       short M41_L01
       mov       rbx,rsi
       xor       rbx,[r10+10]
       cmp       rbx,1
       jbe       short M41_L04
M41_L01:
       test      r11d,r11d
       je        short M41_L02
       inc       r9d
       add       r8d,r9d
       and       r8d,[rax+4]
       cmp       r9d,8
       jl        short M41_L00
M41_L02:
       call      qword ptr [7FB2E6BAD398]
M41_L03:
       nop
       add       rsp,8
       pop       rbx
       pop       rbp
       ret
M41_L04:
       cmp       r11d,[r10]
       jne       short M41_L02
       cmp       ebx,1
       jne       short M41_L02
       mov       rsi,rdx
       call      00007FB364216340
       jmp       short M41_L03
; Total bytes of code 160
```
```assembly
; System.RuntimeType.SanityCheckGenericArguments(System.RuntimeType[], System.RuntimeType[])
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       vzeroupper
       lea       rbp,[rsp+40]
       mov       [rbp-30],rsi
       test      rdi,rdi
       je        near ptr M42_L05
       mov       r15d,[rdi+8]
       test      r15d,r15d
       jle       near ptr M42_L04
       lea       r14,[rdi+10]
       mov       r13d,r15d
M42_L00:
       mov       [rbp-40],r14
       mov       r12,[r14]
       test      r12,r12
       je        near ptr M42_L09
       mov       [rbp-38],r12
       mov       rdi,[r12+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-38]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       near ptr M42_L06
M42_L01:
       cmp       ebx,0F
       je        near ptr M42_L10
       mov       rdi,[r12+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-38]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       near ptr M42_L07
M42_L02:
       cmp       ebx,1B
       je        near ptr M42_L10
       mov       rdi,[r12+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       mov       r12,[rbp-38]
       cmp       dword ptr [7FB3642EBEE0],0
       jne       short M42_L08
M42_L03:
       cmp       ebx,10
       je        near ptr M42_L10
       mov       rdi,7FB2E4801B30
       cmp       r12,rdi
       je        short M42_L10
       mov       r14,[rbp-40]
       add       r14,8
       dec       r13d
       jne       near ptr M42_L00
M42_L04:
       mov       rbx,[rbp-30]
       cmp       [rbx+8],r15d
       jne       near ptr M42_L11
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M42_L05:
       mov       edi,0CCF
       mov       rsi,7FB2E4C44000
       call      qword ptr [7FB2E5B1EF40]
       mov       rdi,rax
       call      qword ptr [7FB2E6BAC2A0]
       int       3
M42_L06:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M42_L01
M42_L07:
       call      CORINFO_HELP_POLL_GC
       jmp       near ptr M42_L02
M42_L08:
       call      CORINFO_HELP_POLL_GC
       jmp       short M42_L03
M42_L09:
       xor       edi,edi
       call      qword ptr [7FB2E6BAC2A0]
       int       3
M42_L10:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       call      qword ptr [7FB2E6BACF30]
       mov       rdi,rax
       mov       rsi,r12
       call      qword ptr [7FB2E6BACE88]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFF768]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
M42_L11:
       mov       rdi,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FB2E6BACF18]
       mov       r14,rax
       mov       [r12+8],r15d
       mov       rdi,offset MT_System.Int32
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       mov       edi,[rbx+8]
       mov       [r15+8],edi
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rdx,r15
       mov       rsi,r12
       mov       rdi,r14
       call      qword ptr [7FB2E5EFF750]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFF768]
       mov       rdi,rbx
       call      CORINFO_HELP_THROW
       int       3
; Total bytes of code 505
```
```assembly
; System.RuntimeMethodHandle.<GetStubIfNeeded>g__GetStubIfNeededWorker|47_0(System.RuntimeMethodHandleInternal, System.RuntimeType, System.RuntimeType[])
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,58
       vzeroupper
       lea       rbp,[rsp+80]
       mov       [rbp-30],rsi
       mov       [rbp-38],rdx
       mov       rbx,rdi
       lea       rdi,[rbp-80]
       call      CORINFO_HELP_INIT_PINVOKE_FRAME
       mov       r15,rax
       mov       rsi,rsp
       mov       [rbp-68],rsi
       mov       rsi,rbp
       mov       [rbp-58],rsi
       vxorps    xmm0,xmm0,xmm0
       vmovups   [rbp-48],xmm0
       lea       rsi,[rbp-30]
       mov       [rbp-48],rsi
       mov       rsi,[rbp-30]
       test      rsi,rsi
       jne       short M43_L03
       xor       edx,edx
M43_L00:
       mov       [rbp-40],rdx
       mov       rsi,[rbp-48]
       mov       rdx,[rbp-40]
       mov       rdi,rbx
       lea       rcx,[rbp-38]
       mov       rax,7FB2E5F68BE8
       mov       [rbp-70],rax
       lea       rax,[M43_L01]
       mov       [rbp-60],rax
       lea       rax,[rbp-80]
       mov       [r15+8],rax
       mov       byte ptr [r15+4],0
       mov       rax,7FB364116570
       call      rax
M43_L01:
       mov       byte ptr [r15+4],1
       cmp       dword ptr [7FB3642EBEE0],0
       je        short M43_L02
       call      qword ptr [7FB3642D83C8]; CORINFO_HELP_STOP_FOR_GC
M43_L02:
       mov       rcx,[rbp-78]
       mov       [r15+8],rcx
       add       rsp,58
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M43_L03:
       mov       rdx,[rsi+18]
       jmp       short M43_L00
; Total bytes of code 208
```
```assembly
; System.RuntimeType.GetMethodBase(System.RuntimeType, System.RuntimeMethodHandleInternal)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,28
       lea       rbp,[rsp+50]
       mov       rbx,rdi
       mov       r15,rsi
       mov       rdi,r15
       call      00007FB364115BA0
       test      eax,eax
       jne       near ptr M44_L07
       mov       rdi,r15
       call      00007FB3641141E0
       mov       rdi,[rax+20]
       add       rdi,10
       mov       r14,[rdi]
       test      r14,r14
       jne       short M44_L00
       mov       rdi,rax
       call      qword ptr [7FB2E5B15C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
       mov       r14,rax
M44_L00:
       mov       r13,r14
       xor       r12d,r12d
       test      rbx,rbx
       cmove     rbx,r13
       cmp       rbx,r13
       jne       near ptr M44_L09
M44_L01:
       test      r12,r12
       jne       short M44_L02
       mov       rdi,r15
       mov       rsi,r13
       call      00007FB3641164C0
       mov       r14,rax
       test      r14,r14
       je        short M44_L02
       jmp       short M44_L03
M44_L02:
       mov       rdi,r15
       mov       rsi,r13
       mov       rdx,r12
       call      qword ptr [7FB2E649FAB0]; System.RuntimeMethodHandle.<GetStubIfNeeded>g__GetStubIfNeededWorker|47_0(System.RuntimeMethodHandleInternal, System.RuntimeType, System.RuntimeType[])
       mov       r14,rax
M44_L03:
       mov       rdi,r14
       call      00007FB364117380
       test      eax,eax
       jne       near ptr M44_L20
       mov       rdi,r14
       call      00007FB364115B20
       test      eax,eax
       je        near ptr M44_L23
       mov       rdi,r14
       call      00007FB364115B60
       test      eax,eax
       jne       near ptr M44_L23
       mov       rdi,[rbx+10]
       test      rdi,rdi
       je        short M44_L04
       mov       rdi,[rdi]
       test      rdi,rdi
       je        short M44_L04
       jmp       short M44_L05
M44_L04:
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFCA08]; System.RuntimeType.InitializeCache()
       mov       rdi,rax
M44_L05:
       mov       rsi,r14
       cmp       [rdi],edi
       call      qword ptr [7FB2E6B25B00]; System.RuntimeType+RuntimeTypeCache.GetGenericMethodInfo(System.RuntimeMethodHandleInternal)
M44_L06:
       nop
       add       rsp,28
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M44_L07:
       mov       rdi,r15
       call      00007FB364115BC0
       test      rax,rax
       je        short M44_L08
       mov       rdi,rax
       mov       rax,[rax]
       mov       rax,[rax+48]
       add       rsp,28
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax+20]
M44_L08:
       xor       eax,eax
       add       rsp,28
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M44_L09:
       mov       rdi,rbx
       mov       rsi,r13
       cmp       [rdi],edi
       call      qword ptr [7FB2E4C4A510]; Precode of System.RuntimeType.IsSubclassOf(System.Type)
       test      eax,eax
       jne       near ptr M44_L01
       mov       rdi,rbx
       call      qword ptr [7FB2E6BAD5D8]
       test      eax,eax
       je        near ptr M44_L13
       mov       rdi,r15
       call      qword ptr [7FB2E6BAD5F0]
       mov       rsi,rax
       mov       rdi,rbx
       mov       edx,9
       mov       ecx,34
       call      qword ptr [7FB2E4C4A3C8]
       mov       rsi,rax
       mov       rdi,offset MT_System.Reflection.MethodBase[]
       call      qword ptr [7FB2E5B158D8]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny(Void*, System.Object)
       mov       r14,rax
       xor       eax,eax
       mov       [rbp-2C],eax
       xor       ecx,ecx
       jmp       short M44_L12
M44_L10:
       mov       [rbp-38],rcx
       mov       rsi,[r14+rcx*8+10]
       mov       rdi,offset MT_System.IRuntimeMethodInfo
       call      qword ptr [7FB2E6496538]; System.Runtime.CompilerServices.CastHelpers.ChkCastInterface(Void*, System.Object)
       mov       rdi,rax
       mov       r11,7FB2E4C50720
       call      qword ptr [r11]
       cmp       rax,r15
       jne       short M44_L11
       mov       edi,1
       mov       [rbp-2C],edi
M44_L11:
       mov       rcx,[rbp-38]
       inc       ecx
M44_L12:
       cmp       [r14+8],ecx
       jg        short M44_L10
       cmp       dword ptr [rbp-2C],0
       jne       near ptr M44_L01
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       call      qword ptr [7FB2E6BACFA8]
       mov       rdi,rax
       mov       rsi,rbx
       mov       rdx,r13
       call      qword ptr [7FB2E5EFF750]
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7FB2E5EFF768]
       mov       rdi,r15
       call      CORINFO_HELP_THROW
       int       3
M44_L13:
       mov       rdi,r13
       cmp       [rdi],edi
       call      qword ptr [7FB2E4C4A280]; System.RuntimeType.get_IsGenericType()
       test      eax,eax
       je        near ptr M44_L19
       mov       rdi,r13
       call      qword ptr [7FB2E4C4A2D0]; Precode of System.RuntimeType.GetGenericTypeDefinition()
       mov       rsi,rax
       mov       rdi,offset MT_System.RuntimeType
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       r14,rax
       mov       rax,rbx
       test      rax,rax
       je        short M44_L16
M44_L14:
       mov       [rbp-40],rax
       mov       rcx,rax
       mov       [rbp-48],rcx
       mov       rdi,rcx
       call      qword ptr [7FB2E4C4A280]; System.RuntimeType.get_IsGenericType()
       test      eax,eax
       je        short M44_L15
       mov       rdi,[rbp-48]
       call      qword ptr [7FB2E4C4A288]; Precode of System.RuntimeType.get_IsGenericTypeDefinition()
       test      eax,eax
       jne       short M44_L15
       mov       rdi,[rbp-40]
       call      qword ptr [7FB2E4C4A2D0]; Precode of System.RuntimeType.GetGenericTypeDefinition()
       mov       rsi,rax
       mov       rdi,offset MT_System.RuntimeType
       call      System.Runtime.CompilerServices.CastHelpers.ChkCastClass(Void*, System.Object)
       mov       rdi,rax
       mov       [rbp-48],rdi
M44_L15:
       mov       rdi,[rbp-48]
       cmp       rdi,r14
       je        short M44_L17
       mov       rdi,[rbp-40]
       call      qword ptr [7FB2E649C750]; System.RuntimeType.GetBaseType()
       mov       rdi,rax
       test      rdi,rdi
       mov       rax,rdi
       jne       short M44_L14
M44_L16:
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r12,rax
       call      qword ptr [7FB2E6BACFA8]
       mov       rdi,rax
       mov       rsi,rbx
       mov       rdx,r13
       call      qword ptr [7FB2E5EFF750]
       mov       rsi,rax
       mov       rdi,r12
       call      qword ptr [7FB2E5EFF768]
       mov       rdi,r12
       call      CORINFO_HELP_THROW
       int       3
M44_L17:
       mov       rdi,[rbp-40]
       mov       r13,rdi
       mov       rdi,r15
       call      00007FB364115B60
       test      eax,eax
       jne       short M44_L18
       mov       rdi,r15
       call      qword ptr [7FB2E6BAD608]
       mov       r12,rax
M44_L18:
       mov       rdi,r15
       mov       rsi,r13
       call      00007FB364116920
       mov       r15,rax
       jmp       near ptr M44_L01
M44_L19:
       mov       rdi,r13
       mov       rsi,rbx
       call      qword ptr [7FB2E4C4A568]; Precode of System.RuntimeType.IsAssignableFrom(System.Reflection.TypeInfo)
       test      eax,eax
       jne       near ptr M44_L01
       call      qword ptr [7FB2E6BACFA8]
       mov       r12,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E4C4A180]
       mov       r15,rax
       mov       rdi,offset MT_System.ArgumentException
       call      CORINFO_HELP_NEWSFAST
       mov       r13,rax
       mov       rdi,r14
       call      qword ptr [7FB2E4C4A180]
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,r12
       call      qword ptr [7FB2E5EFF750]
       mov       rsi,rax
       mov       rdi,r13
       call      qword ptr [7FB2E5EFF768]
       mov       rdi,r13
       call      CORINFO_HELP_THROW
       int       3
M44_L20:
       mov       rdi,[rbx+10]
       test      rdi,rdi
       je        short M44_L21
       mov       r15,[rdi]
       test      r15,r15
       je        short M44_L21
       jmp       short M44_L22
M44_L21:
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFCA08]; System.RuntimeType.InitializeCache()
       mov       r15,rax
M44_L22:
       cmp       [r15],r15b
       lea       rdx,[r15+48]
       mov       rdi,r15
       mov       rsi,7FB2E65C5728
       call      qword ptr [7FB2E5EFC9C0]; System.RuntimeType+RuntimeTypeCache.GetMemberCache[[System.__Canon, System.Private.CoreLib]](MemberInfoCache`1<System.__Canon> ByRef)
       mov       rdi,[r15+48]
       mov       rsi,r13
       mov       rdx,r14
       mov       ecx,1
       cmp       [rdi],edi
       call      qword ptr [7FB2E6497510]; System.RuntimeType+RuntimeTypeCache+MemberInfoCache`1[[System.__Canon, System.Private.CoreLib]].AddMethod(System.RuntimeType, System.RuntimeMethodHandleInternal, CacheType)
       jmp       near ptr M44_L06
M44_L23:
       cmp       qword ptr [rbx+10],0
       je        short M44_L24
       mov       rdi,[rbx+10]
       mov       rdi,[rdi]
       test      rdi,rdi
       je        short M44_L24
       jmp       short M44_L25
M44_L24:
       mov       rdi,rbx
       call      qword ptr [7FB2E5EFCA08]; System.RuntimeType.InitializeCache()
       mov       rdi,rax
M44_L25:
       mov       rsi,r13
       mov       rdx,r14
       cmp       [rdi],edi
       call      qword ptr [7FB2E6BAD620]; System.RuntimeType+RuntimeTypeCache.GetMethod(System.RuntimeType, System.RuntimeMethodHandleInternal)
       jmp       near ptr M44_L06
; Total bytes of code 1055
```
```assembly
; System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       push      r15
       push      rbx
       push      rax
       mov       rbx,rdi
       call      qword ptr [7FB2E5765A48]
       mov       r15,rax
       mov       rdx,[rbx+38]
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [7FB2E576CF00]; Precode of System.Signature..ctor(System.IRuntimeMethodInfo, System.RuntimeType)
       lea       rdi,[rbx+30]
       mov       rsi,r15
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       rax,r15
       add       rsp,8
       pop       rbx
       pop       r15
       ret
; Total bytes of code 56
```
```assembly
; System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,18
       lea       rbp,[rsp+40]
       mov       r15,rdi
       mov       r13,rsi
       mov       rbx,rdx
       mov       r14,rcx
       call      qword ptr [7FB2E575D4E0]
       mov       r12,rax
       lea       rax,[r12+18]
       mov       rsi,rax
       mov       [rbp-40],rsi
       mov       rax,rsi
       cmp       dword ptr [rax],0
       jl        short M46_L01
       cmp       dword ptr [rax],0
       jg        short M46_L00
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,rax
       call      qword ptr [7FB2E576E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M46_L01
M46_L00:
       lea       rax,[r12+14]
       cmp       dword ptr [rax],0
       jl        short M46_L05
       cmp       dword ptr [rax],0
       jg        short M46_L01
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,rax
       call      qword ptr [7FB2E576E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M46_L05
M46_L01:
       add       r12,14
       cmp       dword ptr [r12],0
       jl        short M46_L03
       cmp       dword ptr [r12],0
       jg        short M46_L02
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       mov       rsi,r12
       call      qword ptr [7FB2E576E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M46_L03
M46_L02:
       mov       rsi,[rbp-40]
       cmp       dword ptr [rsi],0
       jl        short M46_L04
       cmp       dword ptr [rsi],0
       jg        short M46_L03
       mov       rdi,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rdi]
       call      qword ptr [7FB2E576E9C0]; Precode of System.LocalAppContextSwitches.GetCachedSwitchValueInternal(System.String, Int32 ByRef)
       test      eax,eax
       je        short M46_L04
M46_L03:
       xor       edi,edi
       mov       [r13],edi
       jmp       short M46_L06
M46_L04:
       mov       dword ptr [r13],15
       jmp       short M46_L06
M46_L05:
       mov       dword ptr [r13],2A
M46_L06:
       mov       r13d,[r15+8]
       mov       edi,r13d
       call      qword ptr [7FB2E5768E70]
       mov       rsi,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E575D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       byte ptr [r14],0
       xor       r12d,r12d
       cmp       r12d,r13d
       jge       near ptr M46_L14
M46_L07:
       mov       eax,r12d
       mov       [rbp-30],rax
       mov       rcx,[r15+rax*8+10]
       mov       [rbp-38],rcx
       mov       rdi,rcx
       cmp       [rdi],edi
       call      qword ptr [7FB2E576D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,10
       jne       short M46_L10
       mov       rax,[rbp-38]
       mov       rdi,[rax+18]
       call      qword ptr [7FB2E576CBA8]
       test      rax,rax
       je        short M46_L08
       mov       rdi,rax
       call      qword ptr [7FB2E576CB40]; Precode of System.RuntimeTypeHandle.GetRuntimeTypeFromHandle(IntPtr)
       mov       rdi,rax
       jmp       short M46_L09
M46_L08:
       xor       edi,edi
M46_L09:
       call      qword ptr [7FB2E576A1E0]
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       near ptr M46_L15
       mov       rcx,[rbp-30]
       lea       rdi,[rdi+rcx*4+10]
       or        dword ptr [rdi],2
       mov       byte ptr [r14],1
       mov       [rbp-38],rax
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7FB2E576D170]; Precode of System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        short M46_L10
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       near ptr M46_L15
       mov       rax,[rbp-30]
       lea       rdi,[rdi+rax*4+10]
       or        dword ptr [rdi],4
M46_L10:
       mov       rdi,[rbp-38]
       call      qword ptr [7FB2E576D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,0F
       je        short M46_L12
       mov       rdi,[rbp-38]
       call      qword ptr [7FB2E576D178]; Precode of System.RuntimeType.GetCorElementType()
       cmp       eax,1B
       je        short M46_L11
       mov       rdi,[rbp-38]
       call      qword ptr [7FB2E576D0E8]; Precode of System.RuntimeType.get_IsActualValueType()
       test      eax,eax
       je        short M46_L13
       mov       rdi,[rbx]
       cmp       r12d,[rdi+8]
       jae       short M46_L15
       mov       rax,[rbp-30]
       lea       rdi,[rdi+rax*4+10]
       or        dword ptr [rdi],3
       mov       rdi,[rbp-38]
       call      qword ptr [7FB2E576D170]; Precode of System.RuntimeType.get_IsNullableOfT()
       test      eax,eax
       je        short M46_L13
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M46_L15
       mov       rcx,[rbp-30]
       lea       rcx,[rax+rcx*4+10]
       or        dword ptr [rcx],4
       jmp       short M46_L13
M46_L11:
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M46_L15
       mov       rcx,[rbp-30]
       lea       rcx,[rax+rcx*4+10]
       or        dword ptr [rcx],1
       jmp       short M46_L13
M46_L12:
       mov       rax,[rbx]
       cmp       r12d,[rax+8]
       jae       short M46_L15
       mov       rcx,[rbp-30]
       lea       rax,[rax+rcx*4+10]
       or        dword ptr [rax],3
M46_L13:
       inc       r12d
       cmp       r12d,r13d
       jl        near ptr M46_L07
M46_L14:
       add       rsp,18
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M46_L15:
       call      qword ptr [7FB2E575D0C8]
       int       3
; Total bytes of code 594
```
```assembly
; System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       push      rbp
       push      r15
       push      r14
       push      rbx
       push      rax
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       xor       r15d,r15d
       mov       rdi,rbx
       cmp       [rdi],edi
       call      qword ptr [7FB2E5776648]; Precode of System.Reflection.RuntimeMethodInfo.get_DeclaringType()
       mov       r14,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E5776670]; Precode of System.Reflection.RuntimeMethodInfo.get_ContainsGenericParameters()
       test      eax,eax
       jne       near ptr M47_L05
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M47_L00
       mov       rdi,rbx
       call      qword ptr [7FB2E5776690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M47_L00:
       mov       rdi,[rax+18]
       call      qword ptr [7FB2E5776698]; Precode of System.Reflection.RuntimeMethodInfo.<ComputeAndUpdateInvocationFlags>g__IsDisallowedByRefType|96_0(System.Type)
       test      eax,eax
       jne       near ptr M47_L05
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M47_L01
       mov       rdi,rbx
       call      qword ptr [7FB2E5776690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M47_L01:
       test      byte ptr [rax+34],2
       jne       short M47_L05
       test      r14,r14
       je        short M47_L03
       mov       rdi,r14
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       test      eax,eax
       jne       short M47_L02
       mov       rdi,r14
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       mov       edi,100
       test      eax,eax
       cmovne    r15d,edi
       jmp       short M47_L03
M47_L02:
       mov       r15d,2
M47_L03:
       mov       rax,[rbx+30]
       test      rax,rax
       jne       short M47_L04
       mov       rdi,rbx
       call      qword ptr [7FB2E5776690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M47_L04:
       mov       rdi,[rax+18]
       cmp       [rdi],edi
       call      qword ptr [7FB2E576D110]; Precode of System.RuntimeType.get_IsByRefLike()
       mov       ecx,r15d
       or        ecx,100
       test      eax,eax
       cmovne    r15d,ecx
       jmp       short M47_L06
M47_L05:
       mov       r15d,2
M47_L06:
       mov       eax,r15d
       or        eax,1
       add       rsp,8
       pop       rbx
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 233
```
```assembly
; System.Reflection.MethodBaseInvoker.InterpretedInvoke_Method(System.Object, IntPtr*)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,98
       lea       rbp,[rsp+0C0]
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-38],rsi
       mov       rdi,[rdi+8]
       mov       [rbp-40],rdi
       lea       rdi,[rbp-38]
       mov       [rbp-0A4],rdi
       mov       rsi,rdx
       mov       [rbp-0AC],rsi
       lea       rdx,[rbp-40]
       mov       [rbp-0B4],rdx
       lea       r8,[rbp-30]
       mov       [rbp-0BC],r8
       xor       ecx,ecx
       mov       [rbp-9C],ecx
       lea       rdi,[rbp-98]
       call      qword ptr [7FB2E575D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-0A4]
       mov       rsi,[rbp-0AC]
       mov       rdx,[rbp-0B4]
       mov       r8,[rbp-0BC]
       mov       ecx,[rbp-9C]
       call      qword ptr [rax]
       lea       rdi,[rbp-98]
       call      qword ptr [7FB2E575D128]; CORINFO_HELP_JIT_PINVOKE_END
       mov       rax,[rbp-30]
       add       rsp,98
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 185
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.Box(System.Runtime.CompilerServices.MethodTable*, Byte ByRef)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       cmp       [r15],r15b
       mov       rdi,rbx
       call      qword ptr [7FB2E576CB80]
       mov       r14,rax
       test      r14,r14
       jne       short M49_L00
       mov       rdi,rbx
       call      qword ptr [7FB2E576CCC8]
       mov       r14,rax
M49_L00:
       test      dword ptr [rbx],1000000
       jne       short M49_L01
       cmp       [r14],r14b
       lea       r13,[r14+8]
       mov       rdi,rbx
       call      qword ptr [7FB2E5775CC0]
       mov       edx,eax
       mov       rdi,r13
       mov       rsi,r15
       call      qword ptr [7FB2E576F090]; Precode of System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       jmp       short M49_L03
M49_L01:
       cmp       [r14],r14b
       lea       rdi,[r14+8]
       mov       esi,[rbx+4]
       add       esi,0FFFFFFF0
       mov       edx,esi
       cmp       rdx,4000
       jbe       short M49_L02
       mov       rsi,r15
       call      qword ptr [7FB2E576C120]
       jmp       short M49_L03
M49_L02:
       mov       rsi,r15
       call      qword ptr [7FB2E576C0F8]
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       je        short M49_L03
       call      qword ptr [7FB2E575D130]; CORINFO_HELP_POLL_GC
M49_L03:
       mov       rax,r14
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 165
```
```assembly
; System.SpanHelpers.ClearWithReferences(IntPtr ByRef, UIntPtr)
       push      rbp
       mov       rbp,rsp
       cmp       rsi,8
       jb        short M50_L01
M50_L00:
       xor       eax,eax
       mov       [rdi+rsi*8-8],rax
       mov       [rdi+rsi*8-10],rax
       mov       [rdi+rsi*8-18],rax
       mov       [rdi+rsi*8-20],rax
       mov       [rdi+rsi*8-28],rax
       mov       [rdi+rsi*8-30],rax
       mov       [rdi+rsi*8-38],rax
       mov       [rdi+rsi*8-40],rax
       add       rsi,0FFFFFFFFFFFFFFF8
       cmp       rsi,8
       jae       short M50_L00
M50_L01:
       cmp       rsi,4
       jb        short M50_L05
       xor       eax,eax
       mov       [rdi+10],rax
       mov       [rdi+18],rax
       mov       [rdi+rsi*8-18],rax
       mov       [rdi+rsi*8-10],rax
M50_L02:
       xor       eax,eax
       mov       [rdi+8],rax
       mov       [rdi+rsi*8-8],rax
M50_L03:
       xor       eax,eax
       mov       [rdi],rax
M50_L04:
       pop       rbp
       ret
M50_L05:
       cmp       rsi,2
       jae       short M50_L02
       test      rsi,rsi
       jne       short M50_L03
       jmp       short M50_L04
; Total bytes of code 119
```
```assembly
; System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
       push      rbp
       mov       rbp,rsp
       mov       rax,rdi
       sub       rax,rsi
       cmp       rax,rdx
       jb        near ptr M51_L11
       mov       rax,rsi
       sub       rax,rdi
       cmp       rax,rdx
       jb        near ptr M51_L11
       lea       rax,[rsi+rdx]
       lea       rcx,[rdi+rdx]
       cmp       rdx,10
       ja        short M51_L02
       test      dl,18
       je        short M51_L00
       mov       rdx,[rsi]
       mov       [rdi],rdx
       mov       rsi,[rax-8]
       mov       [rcx-8],rsi
       jmp       short M51_L05
M51_L00:
       test      dl,4
       je        short M51_L01
       mov       edx,[rsi]
       mov       [rdi],edx
       mov       esi,[rax-4]
       mov       [rcx-4],esi
       jmp       short M51_L05
M51_L01:
       test      rdx,rdx
       je        short M51_L05
       movzx     esi,byte ptr [rsi]
       mov       [rdi],sil
       test      dl,2
       je        short M51_L05
       movsx     rdx,word ptr [rax-2]
       mov       [rcx-2],dx
       jmp       short M51_L05
M51_L02:
       cmp       rdx,40
       ja        short M51_L06
M51_L03:
       vmovups   xmm0,[rsi]
       vmovups   [rdi],xmm0
       cmp       rdx,20
       ja        short M51_L09
M51_L04:
       vmovups   xmm0,[rax-10]
       vmovups   [rcx-10],xmm0
M51_L05:
       vzeroupper
       pop       rbp
       ret
M51_L06:
       cmp       rdx,800
       ja        near ptr M51_L12
       cmp       rdx,100
       jae       short M51_L10
M51_L07:
       mov       r8,rdx
       shr       r8,6
M51_L08:
       vmovdqu   ymm0,ymmword ptr [rsi]
       vmovdqu   ymmword ptr [rdi],ymm0
       vmovdqu   ymm0,ymmword ptr [rsi+20]
       vmovdqu   ymmword ptr [rdi+20],ymm0
       add       rdi,40
       add       rsi,40
       dec       r8
       jne       short M51_L08
       and       rdx,3F
       cmp       rdx,10
       ja        short M51_L03
       jmp       short M51_L04
M51_L09:
       vmovups   xmm0,[rsi+10]
       vmovups   [rdi+10],xmm0
       cmp       rdx,30
       jbe       short M51_L04
       vmovups   xmm0,[rsi+20]
       vmovups   [rdi+20],xmm0
       jmp       short M51_L04
M51_L10:
       mov       r8,rdi
       and       r8,3F
       neg       r8
       add       r8,40
       vmovdqu   ymm0,ymmword ptr [rsi]
       vmovdqu   ymmword ptr [rdi],ymm0
       vmovdqu   ymm0,ymmword ptr [rsi+20]
       vmovdqu   ymmword ptr [rdi+20],ymm0
       add       rsi,r8
       add       rdi,r8
       sub       rdx,r8
       jmp       short M51_L07
M51_L11:
       cmp       rdi,rsi
       jne       short M51_L12
       cmp       [rsi],sil
       jmp       near ptr M51_L05
M51_L12:
       cmp       [rdi],dil
       cmp       [rsi],sil
       vzeroupper
       pop       rbp
       jmp       qword ptr [7FB2E5B166D0]; System.Buffer.MemmoveInternal(Byte ByRef, Byte ByRef, UIntPtr)
; Total bytes of code 321
```
```assembly
; System.RuntimeType.get_IsNullableOfT()
       push      rbp
       mov       rbp,rsp
       mov       rax,[rdi+18]
       test      al,2
       je        short M52_L00
       xor       eax,eax
       jmp       short M52_L01
M52_L00:
       mov       eax,[rax]
       and       eax,0F0000
       cmp       eax,50000
       sete      al
       movzx     eax,al
M52_L01:
       pop       rbp
       ret
; Total bytes of code 36
```
```assembly
; System.Type.get_DefaultBinder()
       push      rbp
       push      rbx
       push      rax
       lea       rbp,[rsp+10]
       call      qword ptr [7FB2E575D6E0]
       mov       rbx,rax
       mov       rax,[rbx]
       test      rax,rax
       jne       short M53_L00
       call      qword ptr [7FB2E5765B38]
       mov       rsi,rax
       mov       rdi,rbx
       test      rdi,rdi
       je        short M53_L01
       xor       edx,edx
       call      qword ptr [7FB2E5773038]
       test      rax,rax
       cmove     rax,[rbx]
M53_L00:
       add       rsp,8
       pop       rbx
       pop       rbp
       ret
M53_L01:
       call      qword ptr [7FB2E5770A88]
       int       3
; Total bytes of code 71
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny_NoCacheLookup(Void*, System.Object)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       sub       rsp,78
       lea       rbp,[rsp+0A0]
       mov       [rbp-30],rsi
       mov       [rbp-94],rdi
       lea       rdx,[rbp-30]
       mov       [rbp-9C],rdx
       xor       esi,esi
       mov       [rbp-8C],esi
       lea       rdi,[rbp-88]
       call      qword ptr [7FB2E575D120]; CORINFO_HELP_JIT_PINVOKE_BEGIN
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       mov       rdi,[rbp-94]
       mov       rdx,[rbp-9C]
       mov       esi,[rbp-8C]
       call      qword ptr [rax]
       mov       ebx,eax
       lea       rdi,[rbp-88]
       call      qword ptr [7FB2E575D128]; CORINFO_HELP_JIT_PINVOKE_END
       xor       eax,eax
       test      ebx,ebx
       cmovne    rax,[rbp-30]
       add       rsp,78
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 133
```
```assembly
; System.RuntimeType.get_IsActualValueType()
       push      rbp
       mov       rbp,rsp
       mov       rax,[rdi+18]
       test      al,2
       je        short M55_L00
       xor       eax,eax
       jmp       short M55_L01
M55_L00:
       mov       eax,[rax]
       and       eax,0C0000
       cmp       eax,40000
       sete      al
       movzx     eax,al
M55_L01:
       pop       rbp
       ret
; Total bytes of code 36
```
```assembly
; System.RuntimeType.GetCorElementType()
       push      rbx
       sub       rsp,10
       vzeroupper
       mov       rbx,rdi
       mov       [rsp+8],rbx
       mov       rdi,[rbx+18]
       mov       rax,7FB3640853B0
       call      rax
       movzx     ebx,al
       cmp       dword ptr [7FB3642EBEE0],0
       jne       short M56_L01
M56_L00:
       mov       eax,ebx
       add       rsp,10
       pop       rbx
       ret
M56_L01:
       call      CORINFO_HELP_POLL_GC
       jmp       short M56_L00
; Total bytes of code 59
```
```assembly
; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
       push      rbp
       push      rbx
       lea       rbp,[rsp+8]
       test      rsi,rsi
       je        near ptr M57_L08
       lea       rbx,[rdi+rsi]
       cmp       rsi,10
       ja        short M57_L02
       test      sil,18
       jne       short M57_L01
       test      sil,4
       jne       short M57_L00
       mov       byte ptr [rdi],0
       test      sil,2
       je        near ptr M57_L08
       mov       word ptr [rbx-2],0
       jmp       near ptr M57_L08
M57_L00:
       xor       esi,esi
       mov       [rdi],esi
       mov       [rbx-4],esi
       jmp       near ptr M57_L08
M57_L01:
       xor       esi,esi
       mov       [rdi],rsi
       mov       [rbx-8],rsi
       jmp       near ptr M57_L08
M57_L02:
       cmp       rsi,40
       jbe       short M57_L06
       cmp       rsi,400
       jbe       short M57_L03
       cmp       [rdi],dil
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       pop       rbx
       pop       rbp
       jmp       qword ptr [rax]
M57_L03:
       cmp       rsi,100
       jb        short M57_L04
       mov       rax,rdi
       and       rax,3F
       neg       rax
       add       rax,40
       xorps     xmm0,xmm0
       movups    [rdi],xmm0
       movups    [rdi+10],xmm0
       movups    [rdi+20],xmm0
       movups    [rdi+30],xmm0
       add       rdi,rax
       sub       rsi,rax
M57_L04:
       mov       rax,rsi
       shr       rax,6
M57_L05:
       xorps     xmm0,xmm0
       movups    [rdi],xmm0
       movups    [rdi+10],xmm0
       movups    [rdi+20],xmm0
       movups    [rdi+30],xmm0
       add       rdi,40
       dec       rax
       jne       short M57_L05
       and       rsi,3F
       cmp       rsi,10
       jbe       short M57_L07
M57_L06:
       xorps     xmm0,xmm0
       movups    [rdi],xmm0
       cmp       rsi,20
       jbe       short M57_L07
       xorps     xmm0,xmm0
       movups    [rdi+10],xmm0
       cmp       rsi,30
       jbe       short M57_L07
       xorps     xmm0,xmm0
       movups    [rdi+20],xmm0
M57_L07:
       xorps     xmm0,xmm0
       movups    [rbx-10],xmm0
M57_L08:
       pop       rbx
       pop       rbp
       ret
; Total bytes of code 251
```
```assembly
; System.Object.GetType()
       push      rbx
       mov       rbx,rdi
       mov       rdi,[rbx]
       mov       rax,[rdi+20]
       add       rax,10
       mov       rax,[rax]
       test      rax,rax
       jne       short M58_L00
       call      qword ptr [7FB2E5B15C68]; System.RuntimeTypeHandle.GetRuntimeTypeFromHandleSlow(IntPtr)
M58_L00:
       nop
       pop       rbx
       ret
; Total bytes of code 32
```
```assembly
; System.RuntimeType.GetBaseType()
       push      rbp
       push      r15
       push      r14
       push      r13
       push      r12
       push      rbx
       push      rax
       lea       rbp,[rsp+30]
       mov       rbx,rdi
       mov       rdi,rbx
       call      qword ptr [7FB2E576D100]; Precode of System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       near ptr M59_L06
       mov       rdi,rbx
       call      qword ptr [7FB2E576CC88]
       test      eax,eax
       jne       short M59_L00
       mov       rdi,rbx
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       jmp       qword ptr [rax]
M59_L00:
       mov       rdi,rbx
       cmp       [rdi],edi
       call      qword ptr [7FB2E576D168]
       mov       r15,rax
       call      qword ptr [7FB2E575D6C8]
       mov       r14,rax
       mov       r13,[r14+8]
       mov       r12d,[r15+8]
       test      r12d,r12d
       jle       short M59_L04
       add       r15,10
M59_L01:
       mov       rdi,[r15]
       call      qword ptr [7FB2E576A1E0]
       mov       [rbp-30],rax
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7FB2E576D100]; Precode of System.RuntimeType.get_IsActualInterface()
       test      eax,eax
       jne       short M59_L03
       mov       rdi,[rbp-30]
       call      qword ptr [7FB2E576CC88]
       test      eax,eax
       je        short M59_L02
       mov       rdi,[rbp-30]
       call      qword ptr [7FB2E576D140]
       mov       edi,eax
       and       edi,4
       and       eax,8
       or        edi,eax
       je        short M59_L03
M59_L02:
       mov       r13,[rbp-30]
M59_L03:
       add       r15,8
       dec       r12d
       jne       short M59_L01
M59_L04:
       cmp       [r14+8],r13
       jne       short M59_L05
       mov       rdi,rbx
       call      qword ptr [7FB2E576D140]
       test      al,8
       cmovne    r13,[r14]
M59_L05:
       mov       rax,r13
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M59_L06:
       xor       eax,eax
       add       rsp,8
       pop       rbx
       pop       r12
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 249
```
```assembly
; System.RuntimeType+IGenericCacheEntry`1[[System.__Canon, System.Private.CoreLib]].CreateAndCache(System.RuntimeType)
       push      rbp
       sub       rsp,110
       lea       rbp,[rsp+110]
       vxorps    xmm8,xmm8,xmm8
       vmovdqu   ymmword ptr [rbp-0F0],ymm8
       vmovdqu   ymmword ptr [rbp-0D0],ymm8
       vmovdqu   ymmword ptr [rbp-0B0],ymm8
       vmovdqu   ymmword ptr [rbp-90],ymm8
       vmovdqu   ymmword ptr [rbp-70],ymm8
       vmovdqa   xmmword ptr [rbp-50],xmm8
       mov       [rbp-30],rdi
       mov       [rbp-38],rdi
       mov       [rbp-40],rsi
       mov       dword ptr [rbp-0E0],3E8
M60_L00:
       mov       eax,[rbp-0E0]
       dec       eax
       mov       [rbp-0E0],eax
       cmp       dword ptr [rbp-0E0],0
       jg        short M60_L01
       lea       rdi,[rbp-0E0]
       xor       esi,esi
       call      CORINFO_HELP_PATCHPOINT
M60_L01:
       mov       rdi,[rbp-40]
       cmp       [rdi],edi
       call      qword ptr [7FB2E5EFE388]; System.RuntimeType.get_Cache()
       mov       rdi,rax
       cmp       [rdi],edi
       call      qword ptr [7FB2E5EFE3A0]; System.RuntimeType+RuntimeTypeCache.get_GenericCache()
       mov       [rbp-48],rax
       mov       rax,[rbp-48]
       mov       rax,[rax]
       mov       [rbp-50],rax
       cmp       qword ptr [rbp-50],0
       jne       near ptr M60_L05
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+20]
       mov       [rbp-0F8],rax
       cmp       qword ptr [rbp-0F8],0
       je        short M60_L02
       mov       rax,[rbp-0F8]
       mov       [rbp-0C8],rax
       jmp       short M60_L03
M60_L02:
       mov       rdi,[rbp-38]
       mov       rsi,7FB2E6300DF0
       call      qword ptr [7FB2E5B1F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0C8],rax
M60_L03:
       mov       rax,[rbp-0C8]
       mov       [rbp-0D0],rax
       mov       rdi,[rbp-40]
       mov       rax,[rbp-0D0]
       call      rax
       mov       [rbp-58],rax
       mov       rdx,[rbp-58]
       mov       rsi,[rbp-48]
       mov       rdi,7FB2E5F8BD40
       xor       ecx,ecx
       call      qword ptr [7FB2E5EFE310]; System.Threading.Interlocked.CompareExchange[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.__Canon, System.__Canon)
       test      rax,rax
       jne       short M60_L04
       mov       rdi,7FB2E5FAC320
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-58]
       add       rsp,110
       pop       rbp
       ret
M60_L04:
       mov       rdi,7FB2E5FAC324
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M60_L00
M60_L05:
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rdi,[rax]
       mov       rsi,[rbp-50]
       call      qword ptr [7FB2E5B158D8]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfAny(Void*, System.Object)
       mov       [rbp-0E8],rax
       mov       rsi,[rbp-0E8]
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rdi,[rax]
       call      qword ptr [7FB2E5B158C0]; System.Runtime.CompilerServices.CastHelpers.ChkCastAny(Void*, System.Object)
       mov       [rbp-60],rax
       cmp       qword ptr [rbp-60],0
       je        short M60_L06
       mov       rdi,7FB2E5FAC328
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-60]
       add       rsp,110
       pop       rbp
       ret
M60_L06:
       mov       rsi,[rbp-50]
       mov       rdi,offset MT_System.RuntimeType+CompositeCacheEntry
       call      qword ptr [7FB2E5B16838]; System.Runtime.CompilerServices.CastHelpers.IsInstanceOfClass(Void*, System.Object)
       mov       [rbp-68],rax
       cmp       qword ptr [rbp-68],0
       jne       near ptr M60_L07
       mov       rdi,offset MT_System.RuntimeType+CompositeCacheEntry
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-0C0],rax
       mov       rdi,[rbp-0C0]
       call      qword ptr [7FB2E5EFE3B8]
       mov       rax,[rbp-0C0]
       mov       [rbp-68],rax
       mov       rax,[rbp-50]
       mov       [rbp-0D8],rax
       mov       rdi,[rbp-0D8]
       mov       rsi,7FB2E5FAC330
       call      CORINFO_HELP_CLASSPROFILE32
       mov       rax,[rbp-0D8]
       mov       [rbp-0F0],rax
       mov       rdi,[rbp-0F0]
       mov       rsi,[rbp-68]
       mov       r11,7FB2E4C50170
       call      qword ptr [r11]
       mov       rcx,[rbp-50]
       mov       rsi,[rbp-48]
       mov       rdx,[rbp-68]
       mov       rdi,7FB2E5F8BD40
       call      qword ptr [7FB2E5EFE310]; System.Threading.Interlocked.CompareExchange[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.__Canon, System.__Canon)
       cmp       rax,[rbp-50]
       jne       near ptr M60_L15
       mov       rdi,7FB2E5FAC438
       call      CORINFO_HELP_COUNTPROFILE32
M60_L07:
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+20]
       mov       [rbp-100],rax
       cmp       qword ptr [rbp-100],0
       je        short M60_L08
       mov       rax,[rbp-100]
       mov       [rbp-80],rax
       jmp       short M60_L09
M60_L08:
       mov       rdi,[rbp-38]
       mov       rsi,7FB2E6300DF0
       call      qword ptr [7FB2E5B1F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-80],rax
M60_L09:
       mov       rax,[rbp-80]
       mov       [rbp-88],rax
       mov       rdi,[rbp-40]
       mov       rax,[rbp-88]
       call      rax
       mov       [rbp-70],rax
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+10]
       mov       [rbp-108],rax
       cmp       qword ptr [rbp-108],0
       je        short M60_L10
       mov       rax,[rbp-108]
       mov       [rbp-90],rax
       jmp       short M60_L11
M60_L10:
       mov       rdi,[rbp-38]
       mov       rsi,7FB2E5F92078
       call      qword ptr [7FB2E5B1F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-90],rax
M60_L11:
       mov       rax,[rbp-90]
       mov       [rbp-98],rax
       mov       rdi,[rbp-68]
       mov       rax,[rbp-98]
       call      rax
       mov       [rbp-0A0],rax
       xor       eax,eax
       mov       [rbp-78],rax
       mov       rax,[rbp-38]
       mov       rax,[rax+30]
       mov       rax,[rax]
       mov       rax,[rax+18]
       mov       [rbp-110],rax
       cmp       qword ptr [rbp-110],0
       je        short M60_L12
       mov       rax,[rbp-110]
       mov       [rbp-0A8],rax
       jmp       short M60_L13
M60_L12:
       mov       rdi,[rbp-38]
       mov       rsi,7FB2E5F92128
       call      qword ptr [7FB2E5B1F228]; System.Runtime.CompilerServices.GenericsHelpers.Class(IntPtr, IntPtr)
       mov       [rbp-0A8],rax
M60_L13:
       mov       rdi,[rbp-0A8]
       mov       rsi,[rbp-0A0]
       mov       rdx,[rbp-70]
       mov       rcx,[rbp-78]
       call      qword ptr [7FB2E5EFE310]; System.Threading.Interlocked.CompareExchange[[System.__Canon, System.Private.CoreLib]](System.__Canon ByRef, System.__Canon, System.__Canon)
       mov       [rbp-0B0],rax
       mov       rax,[rbp-0B0]
       mov       [rbp-0B8],rax
       cmp       qword ptr [rbp-0B0],0
       jne       short M60_L14
       mov       rdi,7FB2E5FAC43C
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-70]
       mov       [rbp-0B8],rax
M60_L14:
       mov       rdi,7FB2E5FAC440
       call      CORINFO_HELP_COUNTPROFILE32
       mov       rax,[rbp-0B8]
       add       rsp,110
       pop       rbp
       ret
M60_L15:
       mov       rdi,7FB2E5FAC444
       call      CORINFO_HELP_COUNTPROFILE32
       jmp       near ptr M60_L00
; Total bytes of code 1081
```
```assembly
; System.Reflection.MethodInvokerCommon.ValidateInvokeTarget(System.Object, System.Reflection.MethodBase)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       test      rbx,rbx
       je        short M61_L00
       mov       rdi,r15
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       mov       rdi,rax
       mov       rsi,rbx
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       [rdi],edi
       call      qword ptr [r11]
       test      eax,eax
       je        short M61_L01
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M61_L00:
       call      qword ptr [7FB2E5766950]
       mov       rbx,rax
       call      qword ptr [7FB2E57704A8]
       mov       rsi,rax
       mov       rdi,rbx
       xor       edx,edx
       call      qword ptr [7FB2E5776B68]
       mov       rdi,rbx
       call      qword ptr [7FB2E575D0B0]; CORINFO_HELP_THROW
       int       3
M61_L01:
       call      qword ptr [7FB2E57704A0]
       mov       r14,rax
       call      qword ptr [7FB2E5766950]
       mov       r13,rax
       mov       rdi,r15
       lea       r11,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       call      qword ptr [r11]
       mov       r15,rax
       mov       rdi,rbx
       call      qword ptr [7FB2E576CB10]; Precode of System.Object.GetType()
       mov       rdx,rax
       mov       rsi,r15
       mov       rdi,r14
       call      qword ptr [7FB2E576F148]
       mov       rsi,rax
       mov       rdi,r13
       xor       edx,edx
       call      qword ptr [7FB2E5776B68]
       mov       rdi,r13
       call      qword ptr [7FB2E575D0B0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 191
```
```assembly
; System.Reflection.MethodBaseInvoker..ctor(System.Reflection.RuntimeMethodInfo)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       lea       rbp,[rsp+20]
       mov       rbx,rdi
       mov       r15,rsi
       mov       rax,[r15+30]
       test      rax,rax
       jne       short M62_L00
       mov       rdi,r15
       call      qword ptr [7FB2E5776690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
M62_L00:
       mov       r14,[rax+8]
       mov       r13,r14
       lea       rdi,[rbx+30]
       mov       rsi,r15
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       lea       rdi,[rbx+28]
       mov       rsi,r13
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       ecx,[r14+8]
       mov       [rbx+40],ecx
       lea       rcx,[rbx+44]
       lea       rsi,[rbx+38]
       lea       rdx,[rbx+20]
       mov       rdi,r13
       call      qword ptr [7FB2E57769A8]; Precode of System.Reflection.MethodInvokerCommon.Initialize(System.RuntimeType[], InvokerStrategy ByRef, InvokerArgFlags[] ByRef, Boolean ByRef)
       mov       rsi,[r15+30]
       test      rsi,rsi
       jne       short M62_L01
       mov       rdi,r15
       call      qword ptr [7FB2E5776690]; Precode of System.Reflection.RuntimeMethodInfo.<get_Signature>g__LazyCreateSignature|25_0()
       mov       rsi,rax
M62_L01:
       lea       rdi,[rbx+8]
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       mov       rdi,r15
       call      qword ptr [7FB2E5776678]; Precode of System.Reflection.RuntimeMethodInfo.ComputeAndUpdateInvocationFlags()
       mov       [rbx+3C],eax
       call      qword ptr [7FB2E57668C0]
       mov       r15,rax
       mov       rdi,r15
       mov       rsi,rbx
       call      qword ptr [7FB2E576AFF8]
       lea       rdi,[rbx+18]
       mov       rsi,r15
       call      qword ptr [7FB2E575D0D8]; CORINFO_HELP_ASSIGN_REF
       nop
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
; Total bytes of code 185
```
```assembly
; System.Reflection.MethodInvokerCommon.DetermineStrategy_ObjSpanArgs(InvokerStrategy ByRef, InvokeFunc_ObjSpanArgs ByRef, System.Reflection.MethodBase, Boolean, Boolean)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,20
       lea       rbp,[rsp+40]
       mov       [rbp-30],rsi
       mov       [rbp-38],rdx
       mov       rbx,rdi
       mov       r13d,r8d
       test      cl,cl
       jne       short M63_L03
       mov       r14,[rbp-38]
       mov       r15,[rbp-30]
       mov       [rbp-28],rbx
       test      byte ptr [rbx],1
       jne       short M63_L01
       mov       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       cmp       dword ptr [rax],0
       jne       short M63_L06
       mov       [rbp-30],r15
       mov       [rbp-38],r14
M63_L00:
       call      qword ptr [7FB2E5784BC8]
       test      eax,eax
       mov       r14,[rbp-38]
       mov       r15,[rbp-30]
       je        short M63_L04
M63_L01:
       call      qword ptr [7FB2E575D608]
       cmp       byte ptr [rax],0
       jne       short M63_L02
       mov       rbx,[rbp-28]
       jmp       short M63_L03
M63_L02:
       movzx     esi,r13b
       mov       rdi,r14
       call      qword ptr [7FB2E5776940]; Precode of System.Reflection.InvokerEmitUtil.CreateInvokeDelegate_ObjSpanArgs(System.Reflection.MethodBase, Boolean)
       mov       rsi,rax
       mov       rdi,r15
       call      qword ptr [7FB2E575D0E0]; CORINFO_HELP_CHECKED_ASSIGN_REF
       mov       rbx,[rbp-28]
M63_L03:
       or        dword ptr [rbx],2
       jmp       short M63_L05
M63_L04:
       mov       rbx,[rbp-28]
       or        dword ptr [rbx],1
M63_L05:
       add       rsp,20
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M63_L06:
       call      qword ptr [7FB2E575D130]; CORINFO_HELP_POLL_GC
       mov       [rbp-30],r15
       mov       [rbp-38],r14
       jmp       short M63_L00
; Total bytes of code 177
```
```assembly
; System.Reflection.MethodBaseInvoker.InvokeDirectByRefWithFewArgs(System.Object, System.Span`1<System.Object>, System.Reflection.BindingFlags)
       push      rbp
       push      r15
       push      r14
       push      r13
       push      rbx
       sub       rsp,30
       lea       rbp,[rsp+50]
       xorps     xmm8,xmm8
       movaps    [rbp-50],xmm8
       movaps    [rbp-40],xmm8
       xor       eax,eax
       mov       [rbp-30],rax
       mov       [rbp-24],r8d
       mov       rbx,rdi
       mov       r13,rsi
       mov       r15,rdx
       mov       r14d,ecx
       test      byte ptr [rbx+38],20
       jne       short M64_L00
       mov       rdx,[rbx+30]
       lea       rsi,[rbx+18]
       lea       rdi,[rbx+38]
       mov       ecx,1
       call      qword ptr [7FB2E57769D0]; Precode of System.Reflection.MethodInvokerCommon.DetermineStrategy_RefArgs(InvokerStrategy ByRef, InvokeFunc_RefArgs ByRef, System.Reflection.MethodBase, Boolean)
M64_L00:
       xorps     xmm0,xmm0
       movups    [rbp-48],xmm0
       movups    [rbp-38],xmm0
       xor       edx,edx
       jmp       short M64_L03
M64_L01:
       cmp       edx,r14d
       jae       short M64_L05
       mov       rdi,[r15+rax*8]
       cmp       [rdi],dil
       add       rdi,8
M64_L02:
       mov       [rsi],rdi
       inc       edx
M64_L03:
       cmp       edx,[rbx+40]
       jge       short M64_L04
       lea       rsi,[rbp-48]
       movsxd    rdi,edx
       lea       rsi,[rsi+rdi*8]
       mov       rdi,[rbx+20]
       cmp       edx,[rdi+8]
       jae       short M64_L05
       mov       eax,edx
       test      byte ptr [rdi+rax*4+10],1
       jne       short M64_L01
       cmp       edx,r14d
       jae       short M64_L05
       lea       rdi,[r15+rax*8]
       jmp       short M64_L02
M64_L04:
       mov       rax,[rbx+18]
       lea       rdx,[rbp-48]
       mov       rsi,r13
       mov       rdi,[rax+8]
       call      qword ptr [rax+18]
       nop
       add       rsp,30
       pop       rbx
       pop       r13
       pop       r14
       pop       r15
       pop       rbp
       ret
M64_L05:
       call      qword ptr [7FB2E575D0C8]
       int       3
       push      rax
       call      qword ptr [7FB2E57690D8]
       mov       rsi,rax
       test      rsi,rsi
       jne       short M64_L06
       xor       eax,eax
       jmp       short M64_L07
M64_L06:
       mov       [rbp-50],rsi
       test      dword ptr [rbp-24],2000000
       sete      al
       movzx     eax,al
M64_L07:
       add       rsp,8
       ret
       push      rax
       call      qword ptr [7FB2E5766958]
       mov       rbx,rax
       mov       rdi,rbx
       mov       rsi,[rbp-50]
       call      qword ptr [7FB2E5776B70]
       mov       rdi,rbx
       call      qword ptr [7FB2E575D0B0]; CORINFO_HELP_THROW
       int       3
; Total bytes of code 276
```
```assembly
; System.Runtime.CompilerServices.CastHelpers.ChkCastClassSpecial(Void*, System.Object)
       push      rbp
       mov       rbp,rsp
       mov       rax,[rsi]
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M65_L01
M65_L00:
       test      rax,rax
       je        short M65_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M65_L01
       test      rax,rax
       je        short M65_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M65_L01
       test      rax,rax
       je        short M65_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       je        short M65_L01
       test      rax,rax
       je        short M65_L02
       mov       rax,[rax+10]
       cmp       rax,rdi
       jne       short M65_L00
M65_L01:
       mov       rax,rsi
       pop       rbp
       ret
M65_L02:
       lea       rax,[System.Reflection.CustomAttributeExtensions.GetCustomAttribute[[System.__Canon, System.Private.CoreLib]](System.Reflection.Assembly)]
       pop       rbp
       jmp       qword ptr [rax]
; Total bytes of code 88
```
```assembly
; Digitemal.DynamicComparer.Internal.PropertyPathResolver+PathCache..ctor()
       push      rbp
       sub       rsp,20
       lea       rbp,[rsp+20]
       vxorps    xmm8,xmm8,xmm8
       vmovdqa   xmmword ptr [rbp-20],xmm8
       xor       eax,eax
       mov       [rbp-10],rax
       mov       [rbp-8],rdi
       mov       rdi,offset MT_System.Object
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-10],rax
       mov       rdi,[rbp-10]
       call      qword ptr [7FB2E5B1C270]; System.Object..ctor()
       mov       rax,[rbp-8]
       lea       rdi,[rax+8]
       mov       rsi,[rbp-10]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,offset MT_System.Collections.Generic.Dictionary<System.String, Digitemal.DynamicComparer.Internal.PropertyPathResolver+ResolvedPath>
       call      CORINFO_HELP_NEWSFAST
       mov       [rbp-18],rax
       call      qword ptr [7FB2E66A7960]; System.StringComparer.get_Ordinal()
       mov       [rbp-20],rax
       mov       rsi,[rbp-20]
       mov       rdi,[rbp-18]
       call      qword ptr [7FB2E66A7978]; System.Collections.Generic.Dictionary`2[[System.__Canon, System.Private.CoreLib],[System.__Canon, System.Private.CoreLib]]..ctor(System.Collections.Generic.IEqualityComparer`1<System.__Canon>)
       mov       rax,[rbp-8]
       lea       rdi,[rax+10]
       mov       rsi,[rbp-18]
       call      CORINFO_HELP_ASSIGN_REF
       mov       rdi,[rbp-8]
       call      qword ptr [7FB2E5B1C270]; System.Object..ctor()
       nop
       add       rsp,20
       pop       rbp
       ret
; Total bytes of code 153
```
```assembly
; System.Runtime.CompilerServices.StaticsHelpers.GetGCStaticBaseSlow(System.Runtime.CompilerServices.MethodTable*)
       push      rbx
       sub       rsp,10
       xor       eax,eax
       mov       [rsp+8],rax
       mov       rbx,rdi
       mov       rdi,rbx
       call      qword ptr [7FB2E5775BF0]; Precode of System.Runtime.CompilerServices.InitHelpers.InitClassSlow(System.Runtime.CompilerServices.MethodTable*)
       mov       rax,[rbx+20]
       mov       rax,[rax-18]
       mov       [rsp+8],rax
       mov       rax,[rsp+8]
       and       rax,0FFFFFFFFFFFFFFFE
       xor       ecx,ecx
       mov       [rsp+8],rcx
       add       rsp,10
       pop       rbx
       ret
; Total bytes of code 59
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.ComparerCreateConstruction()
       push      rbp
       push      r15
       push      rbx
       lea       rbp,[rsp+10]
       mov       rdi,78CFA90009C0
       mov       rbx,[rdi]
       test      rbx,rbx
       je        short M00_L01
M00_L00:
       mov       rdi,offset MT_System.Collections.Generic.ComparisonComparer<ComparisonBenchmarks+Item>
       call      CORINFO_HELP_NEWSFAST
       mov       r15,rax
       lea       rdi,[r15+8]
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       mov       rax,r15
       pop       rbx
       pop       r15
       pop       rbp
       ret
M00_L01:
       mov       rdi,offset MT_System.Comparison<ComparisonBenchmarks+Item>
       call      CORINFO_HELP_NEWSFAST
       mov       rbx,rax
       mov       rsi,78CFA9000988
       mov       rsi,[rsi]
       mov       rdi,rbx
       mov       rdx,78EF0BDA0738
       call      qword ptr [78EF0AD06E08]; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       mov       rdi,78CFA90009C0
       mov       rsi,rbx
       call      CORINFO_HELP_ASSIGN_REF
       jmp       short M00_L00
; Total bytes of code 135
```
```assembly
; System.MulticastDelegate.CtorClosed(System.Object, IntPtr)
       push      r15
       push      r14
       push      rbx
       mov       rbx,rdi
       mov       r15,rsi
       mov       r14,rdx
       test      r15,r15
       je        short M01_L00
       mov       rdi,78EF0BE02BB4
       call      CORINFO_HELP_COUNTPROFILE32
       lea       rdi,[rbx+8]
       mov       rsi,r15
       call      CORINFO_HELP_ASSIGN_REF
       mov       [rbx+18],r14
       pop       rbx
       pop       r14
       pop       r15
       ret
M01_L00:
       mov       rdi,78EF0BE02BB0
       call      CORINFO_HELP_COUNTPROFILE32
       call      qword ptr [78EF0BDAE580]
       int       3
; Total bytes of code 78
```

## .NET 10.0.15 (10.0.1526.53008), X64 RyuJIT AVX2
```assembly
; ComparisonBenchmarks.HandwrittenConstruction()
       push      rax
       mov       rdi,offset MT_ComparisonBenchmarks+HandwrittenItemComparer
       call      CORINFO_HELP_NEWSFAST
       nop
       add       rsp,8
       ret
; Total bytes of code 22
```

