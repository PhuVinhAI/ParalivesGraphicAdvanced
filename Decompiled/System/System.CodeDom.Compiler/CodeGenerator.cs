using System.IO;
using System.Reflection;
using System.Security.Permissions;
using Unity;

namespace System.CodeDom.Compiler;

/// <summary>Provides an example implementation of the <see cref="T:System.CodeDom.Compiler.ICodeGenerator" /> interface. This class is abstract.</summary>
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public abstract class CodeGenerator : ICodeGenerator
{
	/// <summary>Gets the code type declaration for the current class.</summary>
	/// <returns>The code type declaration for the current class.</returns>
	protected CodeTypeDeclaration CurrentClass
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the current member of the class.</summary>
	/// <returns>The current member of the class.</returns>
	protected CodeTypeMember CurrentMember
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the current member name.</summary>
	/// <returns>The name of the current member.</returns>
	protected string CurrentMemberName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the current class name.</summary>
	/// <returns>The current class name.</returns>
	protected string CurrentTypeName
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets or sets the amount of spaces to indent each indentation level.</summary>
	/// <returns>The number of spaces to indent for each indentation level.</returns>
	protected int Indent
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(int);
		}
		set
		{
			Unity.ThrowStub.ThrowNotSupportedException();
		}
	}

	/// <summary>Gets a value indicating whether the current object being generated is a class.</summary>
	/// <returns>
	///   <see langword="true" /> if the current object is a class; otherwise, <see langword="false" />.</returns>
	protected bool IsCurrentClass
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value indicating whether the current object being generated is a delegate.</summary>
	/// <returns>
	///   <see langword="true" /> if the current object is a delegate; otherwise, <see langword="false" />.</returns>
	protected bool IsCurrentDelegate
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value indicating whether the current object being generated is an enumeration.</summary>
	/// <returns>
	///   <see langword="true" /> if the current object is an enumeration; otherwise, <see langword="false" />.</returns>
	protected bool IsCurrentEnum
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value indicating whether the current object being generated is an interface.</summary>
	/// <returns>
	///   <see langword="true" /> if the current object is an interface; otherwise, <see langword="false" />.</returns>
	protected bool IsCurrentInterface
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets a value indicating whether the current object being generated is a value type or struct.</summary>
	/// <returns>
	///   <see langword="true" /> if the current object is a value type or struct; otherwise, <see langword="false" />.</returns>
	protected bool IsCurrentStruct
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return default(bool);
		}
	}

	/// <summary>Gets the token that represents <see langword="null" />.</summary>
	/// <returns>The token that represents <see langword="null" />.</returns>
	protected abstract string NullToken { get; }

	/// <summary>Gets the options to be used by the code generator.</summary>
	/// <returns>An object that indicates the options for the code generator to use.</returns>
	protected CodeGeneratorOptions Options
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Gets the text writer to use for output.</summary>
	/// <returns>The text writer to use for output.</returns>
	protected TextWriter Output
	{
		get
		{
			Unity.ThrowStub.ThrowNotSupportedException();
			return null;
		}
	}

	/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CodeGenerator" /> class.</summary>
	protected CodeGenerator()
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates a line-continuation character and outputs the specified string on a new line.</summary>
	/// <param name="st">The string to write on the new line.</param>
	protected virtual void ContinueOnNewLine(string st)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Creates an escaped identifier for the specified value.</summary>
	/// <param name="value">The string to create an escaped identifier for.</param>
	/// <returns>The escaped identifier for the value.</returns>
	protected abstract string CreateEscapedIdentifier(string value);

	/// <summary>Creates a valid identifier for the specified value.</summary>
	/// <param name="value">A string to create a valid identifier for.</param>
	/// <returns>A valid identifier for the value.</returns>
	protected abstract string CreateValidIdentifier(string value);

	/// <summary>Generates code for the specified argument reference expression.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeArgumentReferenceExpression" /> that indicates the expression to generate code for.</param>
	protected abstract void GenerateArgumentReferenceExpression(CodeArgumentReferenceExpression e);

	/// <summary>Generates code for the specified array creation expression.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeArrayCreateExpression" /> that indicates the expression to generate code for.</param>
	protected abstract void GenerateArrayCreateExpression(CodeArrayCreateExpression e);

	/// <summary>Generates code for the specified array indexer expression.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeArrayIndexerExpression" /> that indicates the expression to generate code for.</param>
	protected abstract void GenerateArrayIndexerExpression(CodeArrayIndexerExpression e);

	/// <summary>Generates code for the specified assignment statement.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeAssignStatement" /> that indicates the statement to generate code for.</param>
	protected abstract void GenerateAssignStatement(CodeAssignStatement e);

	/// <summary>Generates code for the specified attach event statement.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeAttachEventStatement" /> that indicates the statement to generate code for.</param>
	protected abstract void GenerateAttachEventStatement(CodeAttachEventStatement e);

	/// <summary>Generates code for the specified attribute block end.</summary>
	/// <param name="attributes">A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the end of the attribute block to generate code for.</param>
	protected abstract void GenerateAttributeDeclarationsEnd(CodeAttributeDeclarationCollection attributes);

	/// <summary>Generates code for the specified attribute block start.</summary>
	/// <param name="attributes">A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the start of the attribute block to generate code for.</param>
	protected abstract void GenerateAttributeDeclarationsStart(CodeAttributeDeclarationCollection attributes);

	/// <summary>Generates code for the specified base reference expression.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeBaseReferenceExpression" /> that indicates the expression to generate code for.</param>
	protected abstract void GenerateBaseReferenceExpression(CodeBaseReferenceExpression e);

	/// <summary>Generates code for the specified binary operator expression.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeBinaryOperatorExpression" /> that indicates the expression to generate code for.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="e" /> is <see langword="null" />.</exception>
	protected virtual void GenerateBinaryOperatorExpression(CodeBinaryOperatorExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified cast expression.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeCastExpression" /> that indicates the expression to generate code for.</param>
	protected abstract void GenerateCastExpression(CodeCastExpression e);

	/// <summary>Generates code for the specified class member using the specified text writer and code generator options.</summary>
	/// <param name="member">The class member to generate code for.</param>
	/// <param name="writer">The text writer to output code to.</param>
	/// <param name="options">The options to use when generating the code.</param>
	/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.CodeDom.Compiler.CodeGenerator.Output" /> property is not <see langword="null" />.</exception>
	public virtual void GenerateCodeFromMember(CodeTypeMember member, TextWriter writer, CodeGeneratorOptions options)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified comment.</summary>
	/// <param name="e">A <see cref="T:System.CodeDom.CodeComment" /> to generate code for.</param>
	protected abstract void GenerateComment(CodeComment e);

	/// <summary>Generates code for the specified comment statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	/// <exception cref="T:System.ArgumentException">The <see cref="P:System.CodeDom.CodeCommentStatement.Comment" /> property of <paramref name="e" /> is not set.</exception>
	protected virtual void GenerateCommentStatement(CodeCommentStatement e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified comment statements.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected virtual void GenerateCommentStatements(CodeCommentStatementCollection e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified compile unit.</summary>
	/// <param name="e">The compile unit to generate code for.</param>
	protected virtual void GenerateCompileUnit(CodeCompileUnit e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the end of a compile unit.</summary>
	/// <param name="e">The compile unit to generate code for.</param>
	protected virtual void GenerateCompileUnitEnd(CodeCompileUnit e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the start of a compile unit.</summary>
	/// <param name="e">The compile unit to generate code for.</param>
	protected virtual void GenerateCompileUnitStart(CodeCompileUnit e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified conditional statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateConditionStatement(CodeConditionStatement e);

	/// <summary>Generates code for the specified constructor.</summary>
	/// <param name="e">The constructor to generate code for.</param>
	/// <param name="c">The type of the object that this constructor constructs.</param>
	protected abstract void GenerateConstructor(CodeConstructor e, CodeTypeDeclaration c);

	/// <summary>Generates code for the specified decimal value.</summary>
	/// <param name="d">The decimal value to generate code for.</param>
	protected virtual void GenerateDecimalValue(decimal d)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified reference to a default value.</summary>
	/// <param name="e">The reference to generate code for.</param>
	protected virtual void GenerateDefaultValueExpression(CodeDefaultValueExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified delegate creation expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateDelegateCreateExpression(CodeDelegateCreateExpression e);

	/// <summary>Generates code for the specified delegate invoke expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateDelegateInvokeExpression(CodeDelegateInvokeExpression e);

	/// <summary>Generates code for the specified direction expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected virtual void GenerateDirectionExpression(CodeDirectionExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified code directives.</summary>
	/// <param name="directives">The code directives to generate code for.</param>
	protected virtual void GenerateDirectives(CodeDirectiveCollection directives)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for a double-precision floating point number.</summary>
	/// <param name="d">The value to generate code for.</param>
	protected virtual void GenerateDoubleValue(double d)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified entry point method.</summary>
	/// <param name="e">The entry point for the code.</param>
	/// <param name="c">The code that declares the type.</param>
	protected abstract void GenerateEntryPointMethod(CodeEntryPointMethod e, CodeTypeDeclaration c);

	/// <summary>Generates code for the specified event.</summary>
	/// <param name="e">The member event to generate code for.</param>
	/// <param name="c">The type of the object that this event occurs on.</param>
	protected abstract void GenerateEvent(CodeMemberEvent e, CodeTypeDeclaration c);

	/// <summary>Generates code for the specified event reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateEventReferenceExpression(CodeEventReferenceExpression e);

	/// <summary>Generates code for the specified code expression.</summary>
	/// <param name="e">The code expression to generate code for.</param>
	/// <exception cref="T:System.ArgumentNullException">
	///   <paramref name="e" /> is <see langword="null" />.</exception>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="e" /> is not a valid <see cref="T:System.CodeDom.CodeStatement" />.</exception>
	protected void GenerateExpression(CodeExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified expression statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateExpressionStatement(CodeExpressionStatement e);

	/// <summary>Generates code for the specified member field.</summary>
	/// <param name="e">The field to generate code for.</param>
	protected abstract void GenerateField(CodeMemberField e);

	/// <summary>Generates code for the specified field reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateFieldReferenceExpression(CodeFieldReferenceExpression e);

	/// <summary>Generates code for the specified <see langword="goto" /> statement.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateGotoStatement(CodeGotoStatement e);

	/// <summary>Generates code for the specified indexer expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateIndexerExpression(CodeIndexerExpression e);

	/// <summary>Generates code for the specified iteration statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateIterationStatement(CodeIterationStatement e);

	/// <summary>Generates code for the specified labeled statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateLabeledStatement(CodeLabeledStatement e);

	/// <summary>Generates code for the specified line pragma end.</summary>
	/// <param name="e">The end of the line pragma to generate code for.</param>
	protected abstract void GenerateLinePragmaEnd(CodeLinePragma e);

	/// <summary>Generates code for the specified line pragma start.</summary>
	/// <param name="e">The start of the line pragma to generate code for.</param>
	protected abstract void GenerateLinePragmaStart(CodeLinePragma e);

	/// <summary>Generates code for the specified method.</summary>
	/// <param name="e">The member method to generate code for.</param>
	/// <param name="c">The type of the object that this method occurs on.</param>
	protected abstract void GenerateMethod(CodeMemberMethod e, CodeTypeDeclaration c);

	/// <summary>Generates code for the specified method invoke expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateMethodInvokeExpression(CodeMethodInvokeExpression e);

	/// <summary>Generates code for the specified method reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateMethodReferenceExpression(CodeMethodReferenceExpression e);

	/// <summary>Generates code for the specified method return statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateMethodReturnStatement(CodeMethodReturnStatement e);

	/// <summary>Generates code for the specified namespace.</summary>
	/// <param name="e">The namespace to generate code for.</param>
	protected virtual void GenerateNamespace(CodeNamespace e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the end of a namespace.</summary>
	/// <param name="e">The namespace to generate code for.</param>
	protected abstract void GenerateNamespaceEnd(CodeNamespace e);

	/// <summary>Generates code for the specified namespace import.</summary>
	/// <param name="e">The namespace import to generate code for.</param>
	protected abstract void GenerateNamespaceImport(CodeNamespaceImport e);

	/// <summary>Generates code for the specified namespace import.</summary>
	/// <param name="e">The namespace import to generate code for.</param>
	protected void GenerateNamespaceImports(CodeNamespace e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the namespaces in the specified compile unit.</summary>
	/// <param name="e">The compile unit to generate namespaces for.</param>
	protected void GenerateNamespaces(CodeCompileUnit e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the start of a namespace.</summary>
	/// <param name="e">The namespace to generate code for.</param>
	protected abstract void GenerateNamespaceStart(CodeNamespace e);

	/// <summary>Generates code for the specified object creation expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateObjectCreateExpression(CodeObjectCreateExpression e);

	/// <summary>Generates code for the specified parameter declaration expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected virtual void GenerateParameterDeclarationExpression(CodeParameterDeclarationExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified primitive expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="e" /> uses an invalid data type. Only the following data types are valid:  
	///
	/// string  
	///
	/// char  
	///
	/// byte  
	///
	/// Int16  
	///
	/// Int32  
	///
	/// Int64  
	///
	/// Single  
	///
	/// Double  
	///
	/// Decimal</exception>
	protected virtual void GeneratePrimitiveExpression(CodePrimitiveExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified property.</summary>
	/// <param name="e">The property to generate code for.</param>
	/// <param name="c">The type of the object that this property occurs on.</param>
	protected abstract void GenerateProperty(CodeMemberProperty e, CodeTypeDeclaration c);

	/// <summary>Generates code for the specified property reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GeneratePropertyReferenceExpression(CodePropertyReferenceExpression e);

	/// <summary>Generates code for the specified property set value reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GeneratePropertySetValueReferenceExpression(CodePropertySetValueReferenceExpression e);

	/// <summary>Generates code for the specified remove event statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateRemoveEventStatement(CodeRemoveEventStatement e);

	/// <summary>Generates code for a single-precision floating point number.</summary>
	/// <param name="s">The value to generate code for.</param>
	protected virtual void GenerateSingleFloatValue(float s)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Outputs the code of the specified literal code fragment compile unit.</summary>
	/// <param name="e">The literal code fragment compile unit to generate code for.</param>
	protected virtual void GenerateSnippetCompileUnit(CodeSnippetCompileUnit e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Outputs the code of the specified literal code fragment expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateSnippetExpression(CodeSnippetExpression e);

	/// <summary>Outputs the code of the specified literal code fragment class member.</summary>
	/// <param name="e">The member to generate code for.</param>
	protected abstract void GenerateSnippetMember(CodeSnippetTypeMember e);

	/// <summary>Outputs the code of the specified literal code fragment statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected virtual void GenerateSnippetStatement(CodeSnippetStatement e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	/// <exception cref="T:System.ArgumentException">
	///   <paramref name="e" /> is not a valid <see cref="T:System.CodeDom.CodeStatement" />.</exception>
	protected void GenerateStatement(CodeStatement e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified statement collection.</summary>
	/// <param name="stms">The statements to generate code for.</param>
	protected void GenerateStatements(CodeStatementCollection stms)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified this reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateThisReferenceExpression(CodeThisReferenceExpression e);

	/// <summary>Generates code for the specified throw exception statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateThrowExceptionStatement(CodeThrowExceptionStatement e);

	/// <summary>Generates code for the specified <see langword="try...catch...finally" /> statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateTryCatchFinallyStatement(CodeTryCatchFinallyStatement e);

	/// <summary>Generates code for the specified class constructor.</summary>
	/// <param name="e">The class constructor to generate code for.</param>
	protected abstract void GenerateTypeConstructor(CodeTypeConstructor e);

	/// <summary>Generates code for the specified end of the class.</summary>
	/// <param name="e">The end of the class to generate code for.</param>
	protected abstract void GenerateTypeEnd(CodeTypeDeclaration e);

	/// <summary>Generates code for the specified type of expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected virtual void GenerateTypeOfExpression(CodeTypeOfExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified type reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected virtual void GenerateTypeReferenceExpression(CodeTypeReferenceExpression e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified namespace and the classes it contains.</summary>
	/// <param name="e">The namespace to generate classes for.</param>
	protected void GenerateTypes(CodeNamespace e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified start of the class.</summary>
	/// <param name="e">The start of the class to generate code for.</param>
	protected abstract void GenerateTypeStart(CodeTypeDeclaration e);

	/// <summary>Generates code for the specified variable declaration statement.</summary>
	/// <param name="e">The statement to generate code for.</param>
	protected abstract void GenerateVariableDeclarationStatement(CodeVariableDeclarationStatement e);

	/// <summary>Generates code for the specified variable reference expression.</summary>
	/// <param name="e">The expression to generate code for.</param>
	protected abstract void GenerateVariableReferenceExpression(CodeVariableReferenceExpression e);

	/// <summary>Gets the name of the specified data type.</summary>
	/// <param name="value">The type whose name will be returned.</param>
	/// <returns>The name of the data type reference.</returns>
	protected abstract string GetTypeOutput(CodeTypeReference value);

	/// <summary>Gets a value indicating whether the specified value is a valid identifier.</summary>
	/// <param name="value">The value to test for conflicts with valid identifiers.</param>
	/// <returns>
	///   <see langword="true" /> if the value is a valid identifier; otherwise, <see langword="false" />.</returns>
	protected abstract bool IsValidIdentifier(string value);

	/// <summary>Gets a value indicating whether the specified string is a valid identifier.</summary>
	/// <param name="value">The string to test for validity.</param>
	/// <returns>
	///   <see langword="true" /> if the specified string is a valid identifier; otherwise, <see langword="false" />.</returns>
	public static bool IsValidLanguageIndependentIdentifier(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Outputs an argument in an attribute block.</summary>
	/// <param name="arg">The attribute argument to generate code for.</param>
	protected virtual void OutputAttributeArgument(CodeAttributeArgument arg)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified attribute declaration collection.</summary>
	/// <param name="attributes">The attributes to generate code for.</param>
	protected virtual void OutputAttributeDeclarations(CodeAttributeDeclarationCollection attributes)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified <see cref="T:System.CodeDom.FieldDirection" />.</summary>
	/// <param name="dir">One of the enumeration values that indicates the attribute of the field.</param>
	protected virtual void OutputDirection(FieldDirection dir)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified expression list.</summary>
	/// <param name="expressions">The expressions to generate code for.</param>
	protected virtual void OutputExpressionList(CodeExpressionCollection expressions)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified expression list.</summary>
	/// <param name="expressions">The expressions to generate code for.</param>
	/// <param name="newlineBetweenItems">
	///   <see langword="true" /> to insert a new line after each item; otherwise, <see langword="false" />.</param>
	protected virtual void OutputExpressionList(CodeExpressionCollection expressions, bool newlineBetweenItems)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Outputs a field scope modifier that corresponds to the specified attributes.</summary>
	/// <param name="attributes">One of the enumeration values that specifies the attributes.</param>
	protected virtual void OutputFieldScopeModifier(MemberAttributes attributes)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Outputs the specified identifier.</summary>
	/// <param name="ident">The identifier to output.</param>
	protected virtual void OutputIdentifier(string ident)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified member access modifier.</summary>
	/// <param name="attributes">One of the enumeration values that indicates the member access modifier to generate code for.</param>
	protected virtual void OutputMemberAccessModifier(MemberAttributes attributes)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified member scope modifier.</summary>
	/// <param name="attributes">One of the enumeration values that indicates the member scope modifier to generate code for.</param>
	protected virtual void OutputMemberScopeModifier(MemberAttributes attributes)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified operator.</summary>
	/// <param name="op">The operator to generate code for.</param>
	protected virtual void OutputOperator(CodeBinaryOperatorType op)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified parameters.</summary>
	/// <param name="parameters">The parameter declaration expressions to generate code for.</param>
	protected virtual void OutputParameters(CodeParameterDeclarationExpressionCollection parameters)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified type.</summary>
	/// <param name="typeRef">The type to generate code for.</param>
	protected abstract void OutputType(CodeTypeReference typeRef);

	/// <summary>Generates code for the specified type attributes.</summary>
	/// <param name="attributes">One of the enumeration values that indicates the type attributes to generate code for.</param>
	/// <param name="isStruct">
	///   <see langword="true" /> if the type is a struct; otherwise, <see langword="false" />.</param>
	/// <param name="isEnum">
	///   <see langword="true" /> if the type is an enum; otherwise, <see langword="false" />.</param>
	protected virtual void OutputTypeAttributes(TypeAttributes attributes, bool isStruct, bool isEnum)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified object type and name pair.</summary>
	/// <param name="typeRef">The type.</param>
	/// <param name="name">The name for the object.</param>
	protected virtual void OutputTypeNamePair(CodeTypeReference typeRef, string name)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Converts the specified string by formatting it with escape codes.</summary>
	/// <param name="value">The string to convert.</param>
	/// <returns>The converted string.</returns>
	protected abstract string QuoteSnippetString(string value);

	/// <summary>Gets a value indicating whether the specified code generation support is provided.</summary>
	/// <param name="support">The type of code generation support to test for.</param>
	/// <returns>
	///   <see langword="true" /> if the specified code generation support is provided; otherwise, <see langword="false" />.</returns>
	protected abstract bool Supports(GeneratorSupport support);

	/// <summary>Creates an escaped identifier for the specified value.</summary>
	/// <param name="value">The string to create an escaped identifier for.</param>
	/// <returns>The escaped identifier for the value.</returns>
	string ICodeGenerator.CreateEscapedIdentifier(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Creates a valid identifier for the specified value.</summary>
	/// <param name="value">The string to generate a valid identifier for.</param>
	/// <returns>A valid identifier for the specified value.</returns>
	string ICodeGenerator.CreateValidIdentifier(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Generates code for the specified Code Document Object Model (CodeDOM) compilation unit and outputs it to the specified text writer using the specified options.</summary>
	/// <param name="e">The CodeDOM compilation unit to generate code for.</param>
	/// <param name="w">The text writer to output code to.</param>
	/// <param name="o">The options to use for generating code.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="w" /> is not available. <paramref name="w" /> may have been closed before the method call was made.</exception>
	void ICodeGenerator.GenerateCodeFromCompileUnit(CodeCompileUnit e, TextWriter w, CodeGeneratorOptions o)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified Code Document Object Model (CodeDOM) expression and outputs it to the specified text writer.</summary>
	/// <param name="e">The expression to generate code for.</param>
	/// <param name="w">The text writer to output code to.</param>
	/// <param name="o">The options to use for generating code.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="w" /> is not available. <paramref name="w" /> may have been closed before the method call was made.</exception>
	void ICodeGenerator.GenerateCodeFromExpression(CodeExpression e, TextWriter w, CodeGeneratorOptions o)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified Code Document Object Model (CodeDOM) namespace and outputs it to the specified text writer using the specified options.</summary>
	/// <param name="e">The namespace to generate code for.</param>
	/// <param name="w">The text writer to output code to.</param>
	/// <param name="o">The options to use for generating code.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="w" /> is not available. <paramref name="w" /> may have been closed before the method call was made.</exception>
	void ICodeGenerator.GenerateCodeFromNamespace(CodeNamespace e, TextWriter w, CodeGeneratorOptions o)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified Code Document Object Model (CodeDOM) statement and outputs it to the specified text writer using the specified options.</summary>
	/// <param name="e">The statement that contains the CodeDOM elements to translate.</param>
	/// <param name="w">The text writer to output code to.</param>
	/// <param name="o">The options to use for generating code.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="w" /> is not available. <paramref name="w" /> may have been closed before the method call was made.</exception>
	void ICodeGenerator.GenerateCodeFromStatement(CodeStatement e, TextWriter w, CodeGeneratorOptions o)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Generates code for the specified Code Document Object Model (CodeDOM) type declaration and outputs it to the specified text writer using the specified options.</summary>
	/// <param name="e">The type to generate code for.</param>
	/// <param name="w">The text writer to output code to.</param>
	/// <param name="o">The options to use for generating code.</param>
	/// <exception cref="T:System.InvalidOperationException">
	///   <paramref name="w" /> is not available. <paramref name="w" /> may have been closed before the method call was made.</exception>
	void ICodeGenerator.GenerateCodeFromType(CodeTypeDeclaration e, TextWriter w, CodeGeneratorOptions o)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Gets the type indicated by the specified <see cref="T:System.CodeDom.CodeTypeReference" />.</summary>
	/// <param name="type">The type to return.</param>
	/// <returns>The name of the data type reference.</returns>
	string ICodeGenerator.GetTypeOutput(CodeTypeReference type)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return null;
	}

	/// <summary>Gets a value that indicates whether the specified value is a valid identifier for the current language.</summary>
	/// <param name="value">The value to test.</param>
	/// <returns>
	///   <see langword="true" /> if the <paramref name="value" /> parameter is a valid identifier; otherwise, <see langword="false" />.</returns>
	bool ICodeGenerator.IsValidIdentifier(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Gets a value indicating whether the generator provides support for the language features represented by the specified <see cref="T:System.CodeDom.Compiler.GeneratorSupport" /> object.</summary>
	/// <param name="support">The capabilities to test the generator for.</param>
	/// <returns>
	///   <see langword="true" /> if the specified capabilities are supported; otherwise, <see langword="false" />.</returns>
	bool ICodeGenerator.Supports(GeneratorSupport support)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
		return default(bool);
	}

	/// <summary>Throws an exception if the specified value is not a valid identifier.</summary>
	/// <param name="value">The identifier to validate.</param>
	void ICodeGenerator.ValidateIdentifier(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Throws an exception if the specified string is not a valid identifier.</summary>
	/// <param name="value">The identifier to test for validity as an identifier.</param>
	/// <exception cref="T:System.ArgumentException">If the specified identifier is invalid or conflicts with reserved or language keywords.</exception>
	protected virtual void ValidateIdentifier(string value)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}

	/// <summary>Attempts to validate each identifier field contained in the specified <see cref="T:System.CodeDom.CodeObject" /> or <see cref="N:System.CodeDom" /> tree.</summary>
	/// <param name="e">An object to test for invalid identifiers.</param>
	/// <exception cref="T:System.ArgumentException">The specified <see cref="T:System.CodeDom.CodeObject" /> contains an invalid identifier.</exception>
	public static void ValidateIdentifiers(CodeObject e)
	{
		Unity.ThrowStub.ThrowNotSupportedException();
	}
}
